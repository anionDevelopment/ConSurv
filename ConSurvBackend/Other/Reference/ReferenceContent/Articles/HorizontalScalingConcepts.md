# Concepts for the horizontal scaling

This article describes possible concepts to scale ConSurv horizontally and compares them. It is a collection of
options and a recommendation, not a description of an implemented feature: currently there is no mechanism for
horizontal scaling and running multiple ConSurv-containers on the same database is not supported (see
`Other/Reference/Technical/08_Crosscutting-Concepts.md` in the root of the repository).

Throughout this article it is assumed that ConSurv runs as a Docker-container on a Linux-host, behind a
reverse-proxy, and that "scaling horizontally" means: more than one container (possibly on more than one host)
shares the work.

**Goal:** ConSurv stays performant when many users are active at the same time (viewing live-streams and
previews, browsing and playing recordings, using the API). Increasing the availability is explicitly **not** a
goal; it is accepted that the container which holds the configuration and the database remains a single point
of failure. A concept which only adds failover does not meet the goal. Scaling the amount of cameras is a
welcome side-effect, but secondary.

## Why one instance is the limit today

Vertical scaling (a bigger host) is bounded by the following facts, see also [Limits](./Limits.md):

- Every camera costs a set of processes inside of the container: one MediaMTX-process, one FFmpeg-process which
  streams to the media-hub (the one which may occupy an NVENC-session) and up to three FFmpeg-processes which
  read from the media-hub (screenshots, HLS-stream, recording). The load grows linearly with the amount of
  cameras and is mainly bound by CPU, GPU and the network-bandwidth of the host.
- Every viewer costs load in the same process which also runs the cameras. A viewer of a live-stream
  requests the HLS-playlist and a new segment every few seconds, each request is authenticated
  (`[Authenticate]`) and `StreamingController.Stream` reads the whole file into memory (`File.ReadAllBytes`)
  before it is sent. The previews are polled in the same way. The outgoing bandwidth, the memory and the
  requests per second grow linearly with the amount of concurrent viewers and with the bit-rate of the streams,
  independent of the amount of cameras, and they compete for CPU and network with the recording-processes.
- A GeForce-GPU allows at most 8 concurrent NVENC-sessions per system. More cameras fall back to CPU-encoding.
- Cameras are not assigned to an instance: each container would start the processes for **all**
  cameras of the database, so a second container on the same database would duplicate every stream, every
  recording and every screenshot-process.

## Current state

What a second instance would run into:

- **State in memory:** `RuntimeData` (internal states of the cameras, the process-handles and the previews) is a
  singleton in the memory of the process. Also the pending logins of the OIDC-flow
  (`OIDCLoginService._PendingLogins`) and the login-throttling live in the memory. A request which is routed to
  another container does not find them.
- **State on the local filesystem:** the data-folder contains per camera `CameraData/<camera-id>/Screenshots`,
  `Fragments` (HLS-segments) and `Recordings`. `StreamingController` serves the HLS-stream from the local
  `Fragments`-folder, `HousekeepingService` reads the screenshots and deletes screenshots and recordings by
  their age, `BusinessLogicService.GetVideos` lists the recordings from the local folder.
- **Every camera is started by every instance:** `CameraManagementService` iterates over all cameras of the
  database and starts the processes for them. There is no assignment of a camera to an instance.
- **Background-services without coordination:** housekeeping, metrics, the (disabled) motion-detection and the
  start of the cameras are iterating background-services which assume that they are the only one.
- **Shared and ready for it:** the persistent configuration (cameras, users, roles, access-tokens) is stored in
  PostgreSQL or MariaDB (see [EnvironmentDatabases](./EnvironmentDatabases.md)) which are server-databases and
  can be accessed by several clients. The persistent part of the state is therefore already shareable.

## Requirements for a concept

A concept has to be measured against these points:

- **Capacity for concurrent users:** the amount of simultaneously active users (and with it the delivered
  video-bandwidth and the requests per second) grows by adding containers or hosts, and the load of the viewers
  does not slow down the recording.
- **Exclusivity:** a camera is processed by exactly one instance at a time (no duplicated recordings, no
  duplicated NVENC-sessions).
- **No bottleneck on the delivery-path:** the video-data (stream, HLS-segments, recordings) is delivered to the
  viewer from the container which holds it and is not copied through a central container, because the streams
  are the bulk of the traffic.
- **Cheap authorization:** a container which delivers video-data can check whether a request is allowed
  without a round-trip to a central component for every segment.
- **Transparency for the user:** the user-interface and the API do not need to know which instance serves a
  camera; a request for a camera or a recording reaches the right data.
- **Operational complexity:** it can be operated with Docker (Compose or a simple orchestrator) on Linux-hosts,
  without requiring a full Kubernetes-installation. It also has to stay possible to run a single container
  without any additional component, because that is the common installation.
- **Compatibility with existing guarantees:** the isolation of the processes, the retention of recordings, the
  migrations of the database on startup (see "Deployment-processes" in `07_Deployment-View.md`) and the
  GPU-limits remain valid.

## Concepts

### Concept 1: Active/passive (high availability without scaling)

This concept only increases the availability, which is not the goal. It is listed for completeness and
because its lock is a building block of other concepts.

Two containers use the same database, only one of them is active. The active one holds a lock in the
database (for example a row with an expiry-timestamp which it renews regularly, or an advisory-lock of
PostgreSQL); the passive one polls for it and takes over when it is free.

- Advantages: no sharing of work and therefore no change of the data-flow, the smallest change of the code (one
  lock around the startup of cameras and of the background-services), and it provides availability during
  updates and crashes.
- Disadvantages: it does **not** increase the capacity at all, the local data-folder has to be reachable for the
  takeover (shared volume) or the recordings of the failed instance remain on the other host, and the takeover
  interrupts the streams and the recordings.
- It is a useful first step, because the lock is the same mechanism which the following concepts need.

### Concept 2: Partitioning of the cameras across independent instances

Every container is a complete ConSurv with its own database and its own data-folder and serves a fixed subset
of the cameras. A reverse-proxy or a portal in front of them routes by instance.

- Advantages: needs no change of ConSurv at all, failure-domains are completely separated, every instance can
  use its own GPU (this multiplies the NVENC-quota of 8 sessions per system, see [Limits](./Limits.md)), and
  it already works today.
- Disadvantages: users, roles and cameras exist per instance (no single login, no overall view), moving a
  camera between instances is a manual copy of its configuration and its recordings, and the balance of the
  load is decided by the administrator.
- It is the right answer for "more cameras than one host can handle" as long as no other concept exists, and it
  is the baseline against which the others have to justify their complexity.

### Concept 3: Shared database, each camera is owned by exactly one instance (leases)

All containers use the same database and the same user-management. Each camera gets an owner: an instance
claims a camera by writing a lease (instance-id and expiry-timestamp) into the database with a conditional
update, renews it periodically and releases it on shutdown. `CameraManagementService` only starts the processes
of the cameras which the own instance owns. Instances which have free capacity claim unowned cameras, expired
leases are taken over by another instance.

- Advantages: the capacity grows by adding containers, the load-balancing and the failover are automatic, a
  single container behaves exactly as today (it owns all cameras), and only a database is needed as
  coordinator, which already exists.
- Disadvantages: the clock of the hosts matters for the expiry (use the clock of the database instead), a
  split-brain after a network-partition can briefly produce a duplicated recording unless the process checks
  its lease before it starts, the video-data is distributed across the hosts (see the next section), and the
  claim-strategy (how many cameras per instance, how to take the GPU-quota into account) has to be designed.
- The load of the lease-table is negligible (one update per camera per interval).

### Concept 4: Main-container with worker-containers

There is exactly one **main-container** (`ConSurvBackend`, reachable for example as `myservice.example.com`),
which is the single source of truth: it is the only container which writes the configuration (cameras, users,
roles, access-tokens), it runs the database-migrations, it serves the API and it is the **only** container
which delivers the web-application (`ConSurvFrontend`). The FFmpeg-processes (the work which loads the host
most) are **not** run by the main-container: it has no workers of its own and hands all of this work over to
**worker-containers**, of which any number can be started on other servers.

**Code-units**

- `ConSurvBase`: a C#-library-codeunit with the code which both `ConSurvBackend` and `ConSurvWorkerProgram`
  need (for example the contract of the worker-protocol and its versions, the DTOs, the verification of
  signed tokens, the load-report, the FFmpeg-process-handling and the motion-detectors). Both reference it.
- `ConSurvWorkerProgram`: a C#-library-codeunit with the program of a worker (the HTTP-endpoints, the
  FFmpeg-processes, the registration and the reports to the main-container). It references `ConSurvBase`.
- `ConSurvWorker`: a docker-codeunit which packs `ConSurvWorkerProgram` into a Docker-image (analogous to
  how `ConSurv` packs `ConSurvBackend`).
- `ConSurvBackend` references `ConSurvBase` and contains no FFmpeg-processing any more.

**Roles**

- **Workers are required for processing.** Without a worker no camera can be processed. The health-status of
  the main-container is therefore **not healthy** as long as no worker is available (no worker with a fresh
  heartbeat and a compatible version), so that the reverse-proxy and monitoring show the missing capacity.
  The configuration and the login still work in that state.
- **A worker is an HTTP-server.** It has its own HTTP-endpoints for the things it does: HLS-segments, previews
  (screenshots), recordings, and the control-endpoints for the main-container.
- **A worker has its own database-connection, which is strictly read-only.** This is a requirement: a worker
  must never write to the database (no inserts, updates, deletes, no migrations); the connection should use a
  database-user which only has read-permissions, so that this is enforced by the database. **All write-changes
  are always made by the main-container.** If a worker has something to persist (for example a recording-index
  or a state), it reports it to the main-container over the worker-protocol, which writes it. The connection
  can go to the primary database, or to a replica/copy which is updated with a delay of a few seconds (a copy is
  read-only anyway). The main-container is the only one which migrates and writes the configuration; a worker
  which uses a copy must tolerate the delay (a camera which was added a few seconds ago is not known there yet).

**Reachability and domains (key concept)**

- Every worker must be reachable via **https directly by the client** (the browser), not only by the
  main-container. The recommended naming, if the main-container is `myservice.example.com`, is
  `worker1.myservice.example.com`, `worker2.myservice.example.com`, ..., `worker123.myservice.example.com`
  (for example with a wildcard-DNS-entry and a wildcard-certificate for `*.myservice.example.com`, each name
  pointing to the host of the worker).
- `myservice.example.com` knows all of its workers (their public base-URL is part of the registration and the
  configuration).
- **The web-application is only delivered by the main-container.** The workers do not deliver the
  web-application. They allow **CORS** specifically and only for the origin `https://myservice.example.com`
  (the allowed origin is a configuration-value of the worker; no wildcard).
- **The scaling happens in the browser:** the web-application, which is delivered by `myservice.example.com`,
  asks the API of the main-container for the URL of the worker for everything which a worker does (for
  example "where is the stream/preview/recording of camera X?"). The main-container answers with a URL like
  `https://worker2.myservice.example.com/...` plus a token. The web-application then **loads the content
  directly from that worker** per HTTP GET. So the viewer-load (bandwidth, requests, memory) does not pass the
  main-container at all and is spread over the workers.
- **Authorization without a round-trip:** the main-container issues short-lived tokens (for example a JWT with
  camera-id, allowed operation, worker-id and expiry of a few minutes), signed with a key which the workers
  know. A worker verifies the signature locally, needs no request to the main-container per segment and the
  token is sent by the web-application (as header, which CORS allows explicitly; alternatively as a query-parameter).
  The web-application renews the tokens before they expire. Revoking a user takes effect when the token
  expires.

**Assignment, load and heartbeat**

- The main-container decides which worker processes which camera and tells the worker (control-endpoint of
  the worker, or the answer of the worker's poll). A camera is assigned to exactly one worker at a time,
  which holds the assignment only while its heartbeat is fresh (a lease, kept in the main-container); an
  expired assignment is given to another worker. If no worker is available, the cameras are not processed
  and the health-status is not healthy.
- **Every worker must report its load regularly to the main-container** (heartbeat, for example every few
  seconds): CPU, memory, free NVENC-sessions, outgoing bandwidth, amount of assigned cameras and of
  connected viewers, plus its version and protocol-version, see [Metrics](./Metrics.md). A missing report
  means "worker is gone". The main-container uses the reports to choose the worker for new cameras, and to
  move cameras from an overloaded worker (the viewer then simply receives a new URL from the API). Because
  the viewer-load follows the cameras which are watched, popular cameras count more than quiet ones.
- **Updates:** the main-container only assigns work to compatible workers (version/protocol-version
  from the heartbeat). An update starts with the main-container, which runs the migrations; the workers
  follow, and workers which are too old are ignored.
- **Migrations:** only the main-container migrates the database. A worker with a database-copy must check
  that the schema-version fits to its version and otherwise report itself as incompatible.

**Recordings and files**

- Recordings, HLS-segments and screenshots are written by the worker which processes the camera and stay on
  that worker. The main-container keeps an index (camera, time, worker) in the database, so that the API can
  return the URL of the right worker for a recording. When a camera moves, its old recordings stay reachable
  on the old worker (or are moved to object-storage as described below). The retention is executed by the
  worker on its own files, controlled by the retention-period of the assignment.

- Advantages: the main-container stays light (no FFmpeg, no video-path); the load of concurrent viewers and of
  the processing scales by adding workers on any server; the single source of truth stays one place (one
  login, one configuration, one overview); the part which processes the untrusted camera-streams runs in
  separate containers, which also helps with the finding `SEC-23`; workers can be placed close to cameras or
  on hosts with GPUs (every host has its own NVENC-quota, see [Limits](./Limits.md)); the user does not
  notice which worker serves what.
- Disadvantages: **at least one worker is always required**, so the smallest installation is two containers
  (plus database) and the single-container installation does not exist any more; the main-container remains a
  single point of failure for configuration and access (accepted; workers continue recording while it is
  down, only viewing is not possible); every worker needs a public DNS-name, a certificate and an open
  https-port reachable by the clients, which is more effort for operation and firewalls; CORS and the tokens
  must be correct, otherwise the web-application cannot load content from the workers; the protocol between
  main-container and workers has to be designed, versioned and secured (authentication of workers, a
  credential per worker which can be revoked, rotation of the signing-key); a delayed database-copy needs
  tolerant code in the worker; state which lives in `RuntimeData` has to be reported over the protocol.
- It is the recommended target architecture, since it moves processing and viewer-load away from the
  main-container.
- Independent of workers, a cheap and effective first step for the viewer-load is to stop reading the whole
  segment into memory and to let the reverse-proxy cache and serve the (immutable) HLS-segments; this relieves a
  single container too.

**Deployment with Docker:** see `ConSurv/Other/Reference/ReferenceContent/Examples/MinimalDockerComposeFile`,
which contains the main-container, a worker-container (`consurv_worker`) and the database. Example for a
production-setup:

| Name                            | Container | Task                                        |
| ------------------------------- | --------- | ------------------------------------------- |
| `myservice.example.com`         | main      | web-application, API, configuration         |
| `worker1.myservice.example.com` | worker    | FFmpeg-processes, HLS, previews, recordings |
| `worker2.myservice.example.com` | worker    | (analogous, on another server)              |

### Concept 5: Ingestion with a shared media-bus

Instead of every instance pulling the cameras itself, the cameras are ingested once into a central
media-server cluster (for example MediaMTX instances behind a load-balancer, or a message-bus for the video),
and ConSurv-instances consume from it. Processing steps (screenshots, HLS, recording) are then distributed
independently of the ingestion.

- Advantages: ingestion and processing can be scaled separately, and several consumers can read the same
  stream without loading the camera more.
- Disadvantages: every stream is moved through the network once more, the media-server cluster is a new
  critical component, and ConSurv today deliberately uses the media-hub per camera as a local, short-lived part
  of the pipeline. For a surveillance-product with one consumer per stream the benefit is small.
- It only pays off if several consumers per stream exist (for example a motion-detection on dedicated hosts,
  see [MotionDetectionConcepts](./MotionDetectionConcepts.md)).

## Questions which every concept has to answer

### Where do the recordings, the HLS-segments and the screenshots live?

With concepts 3 and 4 the files of a camera are created on the host of the instance which owns it. Options:

- **Local disk plus routing:** the files stay on the local disk of the worker. The request of a user for a
  recording or a stream is routed to the owning instance by the reverse-proxy or answered with a redirect (the
  database knows the owner), not copied through a central container. It needs no shared storage and keeps the traffic local, but
  the recordings of a camera depend on the availability of that host, and after a re-assignment the old
  recordings stay behind on the old host and must still be found there.
- **Shared filesystem:** a network-filesystem (NFS, CephFS) is mounted into all containers, so that every
  instance sees all files. It is the smallest change of the code. The disadvantages: the continuous writing of
  segments and recordings is sensitive to the latency of the network-filesystem, the filesystem becomes the
  bottleneck and a single point of failure, and the time-stamps which `HousekeepingService` uses for the
  retention (`File.GetCreationTimeUtc`) are not reliable on every network-filesystem.
- **Object-storage for finished recordings:** FFmpeg writes the segment of a recording locally, and after it is
  closed it is moved into an S3-compatible storage (for example MinIO) and indexed in the database. The
  retention is then performed by the storage (lifecycle-rules) or by a single housekeeping-instance. The HLS-
  segments and the screenshots stay local, because they are short-lived. It needs an upload-step and the
  index, but is the most robust solution for the recordings, which are the only part with a long lifetime.

The HLS-stream is short-lived and should always be served by the owner of the camera; the same applies to the
preview-screenshots.

### Which state in memory has to move?

- **Camera-internals and process-handles:** they are only meaningful at the owner of the camera and stay local.
  What the other instances need (is the camera available, last error, the latest preview) is requested from the
  owner or published into the database in coarse intervals.
- **OIDC pending logins and login-throttling:** they have to be shared (a table in the database or a small
  cache such as Redis) or the reverse-proxy has to bind a client to an instance (sticky sessions). Sticky
  sessions are the cheapest answer and sufficient for the OIDC-flow, whose entries live only a few minutes.
- **Access-tokens:** they are already persisted in the database and need no change.

### Which background-services run where?

(With concept 4 the FFmpeg-based services run in the workers, the rest in the main-container.)

- **Per instance:** the start of the cameras the instance owns, the metrics of the instance.
- **Once per system:** the housekeeping of recordings and the future evaluation of motion-events, protected by
  the same lock as in concept 1.

### How is the load balanced?

The amount of cameras per instance is a bad measure, because cameras differ in resolution and bit-rate. A
better measure is the load which an instance reports (CPU, free NVENC-sessions, network). The existing
[Metrics](./Metrics.md) are a good source for it. A simple rule is sufficient at first: claim an unowned camera
only while CPU and network of the own instance are below a configured limit.

### How is it deployed with Docker?

All concepts which share the database work with Docker Compose on one host (several services of the same
image) as well as on several hosts. For several hosts without an orchestrator, the leases of concept 3 are
sufficient, because the coordination happens through the database and not through the orchestrator. The
reverse-proxy has to know all instances, use a health-check against the health-endpoint of ConSurv and, if no
state is shared, bind users to an instance. An orchestrator (Docker Swarm, Kubernetes, Nomad) is helpful for
rolling updates and for the placement on GPU-hosts, but is not a prerequisite.

Migrations of the database run on startup. With several instances they must be executed by exactly one of them,
the others wait until they are finished (or only the instance which holds the lock migrates).

## Comparison

| Concept                             | Relieves viewer-load                                    | Capacity for cameras | Change of ConSurv | New components                                  | Single-container stays simple        | Needs shared files  |
| ----------------------------------- | ------------------------------------------------------- | -------------------- | ----------------- | ----------------------------------------------- | ------------------------------------ | ------------------- |
| 1: Active/passive                   | no                                                      | no                   | small             | none                                            | yes                                  | yes (for takeover)  |
| 2: Independent instances per subset | yes (per instance)                                      | yes                  | none              | portal or reverse-proxy                         | yes                                  | no                  |
| 3: Leases per camera                | yes, if requests reach the owner                        | yes                  | mid               | none (database exists)                          | yes                                  | depends (see above) |
| 4: Main-container and workers       | yes (workers deliver the video directly to the browser) | yes                  | large             | worker-protocol, DNS and certificate per worker | no (at least one worker is required) | no                  |
| 5: Shared media-bus                 | partly                                                  | yes                  | large             | media-server cluster                            | no                                   | no                  |

The values are estimations from the properties of the concepts. None of them was measured with ConSurv.

## Parts every concept needs

Independent of the concept, these parts are required and can be built once:

- **An identity of the instance:** every container has a stable id (configuration or generated) which is used
  in leases, logs and metrics.
- **A lock/lease-primitive on the database:** one abstraction (acquire, renew, release, with the time of the
  database) for PostgreSQL and MariaDB, which is used for cameras, housekeeping and migrations.
- **Ownership-information of a camera:** the owner, the lease-expiry and the information where its recordings
  are, which is visible to all instances and to the user-interface.
- **Routing of the requests for video-data:** a way to answer requests for streams, screenshots and recordings
  of a camera which is not owned by the instance which received the request.
- **Migration of the database** for the new tables and columns, including a rule for the mixed-version-situation
  while instances are updated one after the other.
- **Metrics and health-checks per instance,** so that a load-balancer and the claim-strategy can use them.
- **Tests:** tests for the lease-logic with simulated crashes and clock-differences, and an end-to-end-test with
  two containers on one Docker-host which verifies that no camera is recorded twice, plus a load-test with many
  concurrent viewers which shows that the delivery is spread over the workers.

## Recommendation

A staged approach is recommended:

1. **Reduce the load per viewer on the single instance first:** stream segments from disk instead of reading
   them completely into memory, let the reverse-proxy cache the HLS-segments, and measure how many concurrent
   viewers one container handles. This is cheap and shows where the real limit is.
2. **Document concept 2 as the supported way to scale today.** It requires no change and already multiplies the
   capacity including the GPU-quota. The limits of the single instance should be stated together with it.
3. **Build concept 4** (main-container with workers) as the target architecture: first the
   ownership-information of a camera, the assignment with heartbeats and the signed short-lived tokens, then the
   delivery of streams and previews by the workers, then the recordings (index in the database, delivery by the
   worker, optionally object-storage). Existing installations need at least one worker after the change; this has to be announced in the changelog.
4. Concepts 1 and 3 are not needed for the goal (availability is not a goal; the main-container remains a
   single point of failure by decision). Concept 5 is not recommended as long as every stream has exactly one
   consumer.

The decision between these options is open. When it is made, it should be recorded in the architectural
decisions of the product and the section "Performance" of `08_Crosscutting-Concepts.md` should be updated.
