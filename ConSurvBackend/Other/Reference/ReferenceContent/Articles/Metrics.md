# Metrics

This article lists all metrics which ConSurvBackend publishes and explains what they mean and how they can be used.

## Endpoint

The metrics are published in the Prometheus-text-format by the route `/API/Other/Maintenance/Metrics`.

- The endpoint is disabled by default. It is enabled by the value `EnableEndpointMetrics` in the section `MaintenanceRoutesInformation` of the configuration-file. When the configuration-file is generated on the first start, this value is taken from the commandline-parameter `InitialEnableEndpointMetricsValue` (default: `false`).
- The endpoint is available without authentication, because it is typically scraped by a technical user and not by a human user. Block or protect it in the reverse-proxy if it must not be reachable from outside.
- All values are held in memory. They start again at zero when ConSurvBackend is restarted, which Prometheus handles automatically for counters (`rate` and `increase` detect resets).

## Overview

The metrics come from different sources. Only the business-metrics are defined by ConSurv itself; all other metrics are provided by the used libraries and by the .NET-runtime.

| Group                                                       | Prefix                                                | Source                                                       | Relevance for operating ConSurv |
| ----------------------------------------------------------- | ----------------------------------------------------- | ------------------------------------------------------------ | ------------------------------- |
| [Business-metrics](#business-metrics)                       | `ConSurvBackend_Business_`                            | ConSurvBackend                                               | High                            |
| [HTTP-request-counters](#http-request-counters)             | `http_requests_`                                      | GRYLibrary (the api-server-framework used by ConSurvBackend) | Medium                          |
| [Process-metrics](#process-metrics)                         | `process_`, `dotnet_`                                 | prometheus-net (default-collector)                           | Medium                          |
| [ASP.NET-Core-metrics](#aspnet-core-metrics)                | `microsoft_aspnetcore_`                               | .NET-runtime, exported by prometheus-net                     | Medium                          |
| [.NET-runtime-metrics](#net-runtime-metrics)                | `system_runtime_`                                     | .NET-runtime, exported by prometheus-net                     | Low (diagnosis only)            |
| [Socket-metrics](#socket-metrics)                           | `system_net_sockets_`                                 | .NET-runtime, exported by prometheus-net                     | Low (diagnosis only)            |
| [QUIC-metrics](#quic-metrics)                               | `private_internaldiagnostics_system_net_quic_msquic_` | .NET-runtime, exported by prometheus-net                     | None                            |
| [prometheus-net-self-metrics](#prometheus-net-self-metrics) | `prometheus_net_`                                     | prometheus-net                                               | None                            |

### How this list was determined

The business-metrics are defined in the source-code of ConSurvBackend (`Services/BusinessMetrics.cs`), so their list is fixed.

The list of all other metrics was determined on 2026-11-12 by scraping a locally started ConSurvBackend (build-configuration `Development`, operating-system Windows, transient database, no cameras). These metrics are not defined by ConSurv. Their exact set depends on the version of the .NET-runtime, of prometheus-net and of GRYLibrary and on the operating-system, so it can differ slightly in another environment. Additionally, some of them only appear after the corresponding component was used for the first time or after about one minute (see [Metrics which appear later](#metrics-which-appear-later)).

## Business-metrics

These metrics describe the state of the cameras and recordings and are the metrics which are relevant for operating ConSurv.

| Metric                                         | Type    | Labels                     | Unit  | Update                         |
| ---------------------------------------------- | ------- | -------------------------- | ----- | ------------------------------ |
| `ConSurvBackend_Business_DefinedCameras`       | gauge   | -                          | 1     | Once per minute                |
| `ConSurvBackend_Business_StreamingCameras`     | gauge   | -                          | 1     | Once per minute                |
| `ConSurvBackend_Business_MotionEvents_total`   | counter | `camera_id`, `camera_name` | 1     | At the moment of the detection |
| `ConSurvBackend_Business_RecordingsSize_bytes` | gauge   | -                          | bytes | Once per minute                |

The gauges are updated by the background-service `MetricsService`. They are only updated when the background-services are running. This is always the case in a regular run of the application; in other execution-modes (for example in a test-run) only when the commandline-parameter `RunBackgroundProcesses` is set. Otherwise they stay at `0`.

### ConSurvBackend_Business_DefinedCameras

The amount of cameras which are defined in ConSurv, independent of whether they currently work or not.

### ConSurvBackend_Business_StreamingCameras

The amount of defined cameras which currently provide a stream.

A camera counts as streaming when the camera-management-service has determined that its media-hub provides the stream (runtime-state `Available`). A camera which is still starting (runtime-state `Starting`) or which is not reachable (runtime-state `NotAvailable`) is not counted. The runtime-state of a camera which was removed in the meantime is ignored.

`ConSurvBackend_Business_DefinedCameras - ConSurvBackend_Business_StreamingCameras` is therefore the amount of cameras which do not provide a stream at the moment, which is a good value for an alert.

### ConSurvBackend_Business_MotionEvents_total

The amount of detected motion-events per camera since the start of ConSurvBackend.

- The labels `camera_id` and `camera_name` identify the camera. `camera_name` exists for readability in dashboards. When a camera is renamed, a new time-series begins for it.
- The time-series of a camera only exists after its first motion-event. A camera without any motion-event therefore shows "no data" instead of `0`.
- Because it is a counter, the absolute value is not meaningful. Use `increase` or `rate` to get the amount of events in a time-range.

Attention: The motion-detection is currently deactivated in ConSurvBackend (it requires OpenCV, which can currently not be loaded on Linux). As long as it is deactivated, no motion-events are detected and this metric has no time-series.

### ConSurvBackend_Business_RecordingsSize_bytes

The disk-space which is used by the recordings of all cameras. This is the sum of the sizes of all files in the recordings-folders of all cameras (`<data-folder>/CameraData/<camera-id>/Recordings`, including sub-folders). The previews (screenshots) and the HLS-segments of the live-view are not included.

The value decreases when the housekeeping-service deletes recordings which exceeded the configured retention-period (`VideoRetentionPeriod`).

## HTTP-request-counters

These counters are provided by GRYLibrary and count the HTTP-requests which were answered by ConSurvBackend, grouped by the class of the response-status-code.

| Metric                | Type    | Labels   | Meaning                                                        |
| --------------------- | ------- | -------- | -------------------------------------------------------------- |
| `http_requests_sum`   | counter | `domain` | All HTTP-requests                                              |
| `http_requests_2xx`   | counter | `domain` | HTTP-requests with a response-status-code `2xx` (success)      |
| `http_requests_3xx`   | counter | `domain` | HTTP-requests with a response-status-code `3xx` (redirect)     |
| `http_requests_4xx`   | counter | `domain` | HTTP-requests with a response-status-code `4xx` (client-error) |
| `http_requests_5xx`   | counter | `domain` | HTTP-requests with a response-status-code `5xx` (server-error) |
| `http_requests_other` | counter | `domain` | HTTP-requests with any other response-status-code              |

Observations from the scrape described above (not verified in the source-code of GRYLibrary):

- Every counter additionally has a time-series without the label `domain` which stayed at `0`. The counted requests appear in the time-series with the label `domain` (the configured domain of the server).
- The requests to `/API/Other/Maintenance/Metrics` and `/API/Other/Maintenance/HealthCheck` were not counted. Assumption: GRYLibrary skips the routes which are configured as not-logged routes (`NotLoggedRoutes`), so the scrapes of Prometheus and the health-checks do not distort the counters.

A rising `http_requests_5xx` indicates errors inside ConSurvBackend and is a good value for an alert.

## Process-metrics

These metrics are provided by the default-collector of prometheus-net and describe the process of ConSurvBackend.

| Metric                          | Type    | Labels       | Meaning                                                      |
| ------------------------------- | ------- | ------------ | ------------------------------------------------------------ |
| `process_start_time_seconds`    | gauge   | -            | Start time of the process as unix-timestamp in seconds       |
| `process_cpu_seconds_total`     | counter | -            | CPU-time (user and system) used by the process in seconds    |
| `process_virtual_memory_bytes`  | gauge   | -            | Virtual memory size of the process in bytes                  |
| `process_working_set_bytes`     | gauge   | -            | Physical memory currently used by the process in bytes       |
| `process_private_memory_bytes`  | gauge   | -            | Private memory size of the process in bytes                  |
| `process_open_handles`          | gauge   | -            | Amount of open handles (files, sockets, ...)                 |
| `process_num_threads`           | gauge   | -            | Amount of threads of the process                             |
| `dotnet_total_memory_bytes`     | gauge   | -            | Memory known to be allocated on the managed heap in bytes    |
| `dotnet_collection_count_total` | counter | `generation` | Amount of garbage-collections per generation (`0`, `1`, `2`) |

Notes:

- These metrics only describe ConSurvBackend itself. The FFmpeg- and MediaMTX-processes which ConSurvBackend starts per camera are separate processes and are not included, although they typically need far more CPU and memory than ConSurvBackend.
- `time() - process_start_time_seconds` is the uptime; a sudden drop of it shows a restart.

## ASP.NET-Core-metrics

These metrics are provided by ASP.NET Core (the web-framework below ConSurvBackend) and are exported by prometheus-net. They describe the processing of HTTP-requests and connections.

### Requests

| Metric                                                           | Type      | Labels                                                                                                     | Meaning                                                         |
| ---------------------------------------------------------------- | --------- | ---------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------- |
| `microsoft_aspnetcore_hosting_http_server_request_duration`      | histogram | `http_request_method`, `http_response_status_code`, `http_route`, `network_protocol_version`, `url_scheme` | Duration of HTTP-requests in seconds                            |
| `microsoft_aspnetcore_hosting_http_server_active_requests`       | gauge     | -                                                                                                          | Amount of HTTP-requests which are currently processed           |
| `microsoft_aspnetcore_hosting_total_requests`                    | gauge     | -                                                                                                          | Amount of HTTP-requests since the start                         |
| `microsoft_aspnetcore_hosting_current_requests`                  | gauge     | -                                                                                                          | Amount of HTTP-requests which are currently processed           |
| `microsoft_aspnetcore_hosting_failed_requests`                   | gauge     | -                                                                                                          | Amount of failed HTTP-requests since the start                  |
| `microsoft_aspnetcore_hosting_requests_per_second_total`         | counter   | -                                                                                                          | Request-rate                                                    |
| `microsoft_aspnetcore_routing_aspnetcore_routing_match_attempts` | gauge     | `http_route`, `aspnetcore_routing_match_status`, `aspnetcore_routing_is_fallback`                          | Amount of attempts to match a request to an endpoint, per route |

`microsoft_aspnetcore_hosting_http_server_request_duration` is the most useful metric of this group, because it allows to calculate the response-time per route, for example as 95th percentile:
`histogram_quantile(0.95, sum by (le, http_route) (rate(microsoft_aspnetcore_hosting_http_server_request_duration_bucket[5m])))`

### Connections (Kestrel)

| Metric                                                                | Type      | Labels                                                                                                                    | Meaning                                                  |
| --------------------------------------------------------------------- | --------- | ------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------- |
| `microsoft_aspnetcore_server_kestrel_kestrel_connection_duration`     | histogram | `network_protocol_name`, `network_protocol_version`, `network_transport`, `network_type`, `server_address`, `server_port` | Duration of connections in seconds                       |
| `microsoft_aspnetcore_server_kestrel_kestrel_active_connections`      | gauge     | -                                                                                                                         | Amount of currently active connections                   |
| `microsoft_aspnetcore_server_kestrel_kestrel_queued_connections`      | gauge     | -                                                                                                                         | Amount of connections which wait to be started           |
| `microsoft_aspnetcore_server_kestrel_current_connections`             | gauge     | -                                                                                                                         | Amount of currently open connections                     |
| `microsoft_aspnetcore_server_kestrel_total_connections`               | gauge     | -                                                                                                                         | Amount of connections since the start                    |
| `microsoft_aspnetcore_server_kestrel_connections_per_second_total`    | counter   | -                                                                                                                         | Connection-rate                                          |
| `microsoft_aspnetcore_server_kestrel_connection_queue_length`         | gauge     | -                                                                                                                         | Length of the connection-queue                           |
| `microsoft_aspnetcore_server_kestrel_request_queue_length`            | gauge     | -                                                                                                                         | Length of the request-queue                              |
| `microsoft_aspnetcore_server_kestrel_current_upgraded_requests`       | gauge     | -                                                                                                                         | Amount of upgraded requests (websockets)                 |
| `microsoft_aspnetcore_server_kestrel_current_tls_handshakes`          | gauge     | -                                                                                                                         | Amount of TLS-handshakes which are currently in progress |
| `microsoft_aspnetcore_server_kestrel_total_tls_handshakes`            | gauge     | -                                                                                                                         | Amount of TLS-handshakes since the start                 |
| `microsoft_aspnetcore_server_kestrel_failed_tls_handshakes`           | gauge     | -                                                                                                                         | Amount of failed TLS-handshakes since the start          |
| `microsoft_aspnetcore_server_kestrel_tls_handshakes_per_second_total` | counter   | -                                                                                                                         | TLS-handshake-rate                                       |

ConSurvBackend is typically operated with HTTP behind a reverse-proxy which terminates TLS, so the TLS-metrics typically stay at `0`.

### Memory-pool

| Metric                                                             | Type  | Meaning                                                                      |
| ------------------------------------------------------------------ | ----- | ---------------------------------------------------------------------------- |
| `microsoft_aspnetcore_memorypool_aspnetcore_memory_pool_pooled`    | gauge | Bytes which are currently pooled and available for reuse                     |
| `microsoft_aspnetcore_memorypool_aspnetcore_memory_pool_rented`    | gauge | Bytes which were rented from the memory-pool since the start                 |
| `microsoft_aspnetcore_memorypool_aspnetcore_memory_pool_allocated` | gauge | Bytes which were newly allocated because the pool had not enough free memory |
| `microsoft_aspnetcore_memorypool_aspnetcore_memory_pool_evicted`   | gauge | Bytes which were removed from the pool because they were idle                |

## .NET-runtime-metrics

These metrics describe the internals of the .NET-runtime (garbage-collector, JIT-compiler, thread-pool). They are only relevant for the diagnosis of performance- or memory-problems of ConSurvBackend itself.

The .NET-runtime provides most of these values twice, via two different mechanisms which prometheus-net both exports: the newer meters (prefix `system_runtime_dotnet_`) and the older event-counters (prefix `system_runtime_` without `dotnet_`). Both describe the same things; for new dashboards prefer the meters.

### Meters (system_runtime_dotnet_)

| Metric                                                             | Labels               | Unit    | Meaning                                                           |
| ------------------------------------------------------------------ | -------------------- | ------- | ----------------------------------------------------------------- |
| `system_runtime_dotnet_gc_collections`                             | `gc_heap_generation` | 1       | Amount of garbage-collections since the start                     |
| `system_runtime_dotnet_gc_heap_total_allocated`                    | -                    | bytes   | Bytes allocated on the managed heap since the start               |
| `system_runtime_dotnet_gc_last_collection_heap_size`               | `gc_heap_generation` | bytes   | Size of the managed heap at the last garbage-collection           |
| `system_runtime_dotnet_gc_last_collection_heap_fragmentation_size` | `gc_heap_generation` | bytes   | Fragmentation of the managed heap at the last garbage-collection  |
| `system_runtime_dotnet_gc_last_collection_memory_committed_size`   | -                    | bytes   | Committed virtual memory of the garbage-collector                 |
| `system_runtime_dotnet_gc_pause_time`                              | -                    | seconds | Total time the process was paused by the garbage-collector        |
| `system_runtime_dotnet_process_memory_working_set`                 | -                    | bytes   | Physical memory used by the process                               |
| `system_runtime_dotnet_process_cpu_time`                           | `cpu_mode`           | seconds | CPU-time used by the process, per mode (`user`, `system`)         |
| `system_runtime_dotnet_process_cpu_count`                          | -                    | 1       | Amount of processors available to the process                     |
| `system_runtime_dotnet_jit_compiled_methods`                       | -                    | 1       | Amount of methods compiled by the JIT-compiler                    |
| `system_runtime_dotnet_jit_compiled_il_size`                       | -                    | bytes   | Amount of IL-code compiled by the JIT-compiler                    |
| `system_runtime_dotnet_jit_compilation_time`                       | -                    | seconds | Time spent in the JIT-compiler                                    |
| `system_runtime_dotnet_monitor_lock_contentions`                   | -                    | 1       | Amount of lock-contentions since the start                        |
| `system_runtime_dotnet_thread_pool_thread_count`                   | -                    | 1       | Amount of thread-pool-threads                                     |
| `system_runtime_dotnet_thread_pool_work_item_count`                | -                    | 1       | Amount of work-items completed by the thread-pool since the start |
| `system_runtime_dotnet_thread_pool_queue_length`                   | -                    | 1       | Amount of work-items waiting in the thread-pool                   |
| `system_runtime_dotnet_timer_count`                                | -                    | 1       | Amount of active timers                                           |
| `system_runtime_dotnet_assembly_count`                             | -                    | 1       | Amount of loaded assemblies                                       |
| `system_runtime_dotnet_exceptions`                                 | `error_type`         | 1       | Amount of exceptions thrown in managed code since the start       |

Attention: prometheus-net exports all meters except histograms with the Prometheus-type `gauge`, also those which are counters in .NET (for example `system_runtime_dotnet_gc_collections`). `rate` and `increase` still work for them as long as the process does not restart.

### Event-counters (system_runtime_)

| Metric                                                  | Type    | Unit         | Meaning                                           |
| ------------------------------------------------------- | ------- | ------------ | ------------------------------------------------- |
| `system_runtime_cpu_usage`                              | gauge   | percent      | CPU-usage of the process                          |
| `system_runtime_working_set`                            | gauge   | megabytes    | Physical memory used by the process               |
| `system_runtime_gc_heap_size`                           | gauge   | megabytes    | Size of the managed heap                          |
| `system_runtime_gc_committed`                           | gauge   | megabytes    | Committed memory of the garbage-collector         |
| `system_runtime_gc_fragmentation`                       | gauge   | percent      | Fragmentation of the managed heap                 |
| `system_runtime_time_in_gc`                             | gauge   | percent      | Share of time spent in the garbage-collector      |
| `system_runtime_total_pause_time_by_gc_total`           | counter | milliseconds | Time paused by the garbage-collector              |
| `system_runtime_gen_0_gc_count_total`                   | counter | 1            | Amount of garbage-collections of generation 0     |
| `system_runtime_gen_1_gc_count_total`                   | counter | 1            | Amount of garbage-collections of generation 1     |
| `system_runtime_gen_2_gc_count_total`                   | counter | 1            | Amount of garbage-collections of generation 2     |
| `system_runtime_gen_0_gc_budget`                        | gauge   | megabytes    | Budget of generation 0                            |
| `system_runtime_gen_0_size`                             | gauge   | bytes        | Size of generation 0                              |
| `system_runtime_gen_1_size`                             | gauge   | bytes        | Size of generation 1                              |
| `system_runtime_gen_2_size`                             | gauge   | bytes        | Size of generation 2                              |
| `system_runtime_loh_size`                               | gauge   | bytes        | Size of the large-object-heap                     |
| `system_runtime_poh_size`                               | gauge   | bytes        | Size of the pinned-object-heap                    |
| `system_runtime_alloc_total`                            | counter | bytes        | Allocated bytes                                   |
| `system_runtime_exception_count_total`                  | counter | 1            | Amount of thrown exceptions                       |
| `system_runtime_monitor_lock_contention_count_total`    | counter | 1            | Amount of lock-contentions                        |
| `system_runtime_threadpool_thread_count`                | gauge   | 1            | Amount of thread-pool-threads                     |
| `system_runtime_threadpool_queue_length`                | gauge   | 1            | Amount of work-items waiting in the thread-pool   |
| `system_runtime_threadpool_completed_items_count_total` | counter | 1            | Amount of completed work-items of the thread-pool |
| `system_runtime_active_timer_count`                     | gauge   | 1            | Amount of active timers                           |
| `system_runtime_assembly_count`                         | gauge   | 1            | Amount of loaded assemblies                       |
| `system_runtime_il_bytes_jitted`                        | gauge   | bytes        | Amount of IL-code compiled by the JIT-compiler    |
| `system_runtime_methods_jitted_count`                   | gauge   | 1            | Amount of methods compiled by the JIT-compiler    |
| `system_runtime_time_in_jit_total`                      | counter | milliseconds | Time spent in the JIT-compiler                    |

## Socket-metrics

These metrics describe the network-sockets of the process ConSurvBackend (not of the FFmpeg- and MediaMTX-processes, which receive the camera-streams).

| Metric                                                 | Type  | Meaning                                            |
| ------------------------------------------------------ | ----- | -------------------------------------------------- |
| `system_net_sockets_incoming_connections_established`  | gauge | Amount of established incoming connections         |
| `system_net_sockets_outgoing_connections_established`  | gauge | Amount of established outgoing connections         |
| `system_net_sockets_current_outgoing_connect_attempts` | gauge | Amount of outgoing connection-attempts in progress |
| `system_net_sockets_bytes_received`                    | gauge | Received bytes since the start                     |
| `system_net_sockets_bytes_sent`                        | gauge | Sent bytes since the start                         |
| `system_net_sockets_datagrams_received`                | gauge | Received UDP-datagrams since the start             |
| `system_net_sockets_datagrams_sent`                    | gauge | Sent UDP-datagrams since the start                 |

## QUIC-metrics

The .NET-runtime additionally publishes internal diagnostic-values of its QUIC-implementation (MsQuic), all with the prefix `private_internaldiagnostics_system_net_quic_msquic_msquic_` (for example `..._connection_created`, `..._packet_dropped`, `..._udp_recv_bytes`, `..._threadpool_work_oper_queue_depth`). As the prefix says, they are private diagnostic-values of the runtime. ConSurvBackend does not use QUIC (HTTP/3), so these values have no meaning for operating ConSurv and can be ignored. They were observed on Windows; whether they exist on Linux depends on whether MsQuic is available there.

## prometheus-net-self-metrics

These metrics describe the metric-library prometheus-net itself and are only useful to detect a growing amount of time-series.

| Metric                                                       | Type    | Labels        | Meaning                                                        |
| ------------------------------------------------------------ | ------- | ------------- | -------------------------------------------------------------- |
| `prometheus_net_metric_families`                             | gauge   | `metric_type` | Amount of registered metric-families per type                  |
| `prometheus_net_metric_instances`                            | gauge   | `metric_type` | Amount of registered metric-instances per type                 |
| `prometheus_net_metric_timeseries`                           | gauge   | `metric_type` | Amount of generated time-series per type                       |
| `prometheus_net_exemplars_recorded_total`                    | counter | -             | Amount of recorded exemplars                                   |
| `prometheus_net_eventcounteradapter_sources_connected_total` | gauge   | -             | Amount of event-sources connected to the event-counter-adapter |
| `prometheus_net_meteradapter_instruments_connected`          | gauge   | -             | Amount of instruments connected to the meter-adapter           |

## Metrics which appear later

Not every metric is present directly after the start:

- The meters and event-counters of the .NET-runtime and of ASP.NET Core (prefixes `system_runtime_`, `microsoft_aspnetcore_`, `system_net_sockets_`) are collected by prometheus-net in an interval. Directly after the start they are listed without values or are missing completely; after about one minute they have values.
- Metrics with labels (for example `microsoft_aspnetcore_hosting_http_server_request_duration` per route or `ConSurvBackend_Business_MotionEvents_total` per camera) only get a time-series when the corresponding event happened for the first time.

## Example-queries for Grafana

| Purpose                                   | Query                                                                                                                            |
| ----------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| Motion-events per hour and camera         | `sum by (camera_name) (increase(ConSurvBackend_Business_MotionEvents_total[1h]))`                                                |
| Motion-events per hour of all cameras     | `sum(increase(ConSurvBackend_Business_MotionEvents_total[1h]))`                                                                  |
| Cameras which do not provide a stream     | `ConSurvBackend_Business_DefinedCameras - ConSurvBackend_Business_StreamingCameras`                                              |
| Used disk-space of the recordings         | `ConSurvBackend_Business_RecordingsSize_bytes` (unit in Grafana: "bytes(IEC)")                                                   |
| Growth of the recordings per day          | `delta(ConSurvBackend_Business_RecordingsSize_bytes[1d])`                                                                        |
| Server-errors per minute                  | `sum(rate(http_requests_5xx[5m])) * 60`                                                                                          |
| Response-time per route (95th percentile) | `histogram_quantile(0.95, sum by (le, http_route) (rate(microsoft_aspnetcore_hosting_http_server_request_duration_bucket[5m])))` |
| CPU-usage of ConSurvBackend (in cores)    | `rate(process_cpu_seconds_total[5m])`                                                                                            |
| Memory-usage of ConSurvBackend            | `process_working_set_bytes`                                                                                                      |
| Uptime                                    | `time() - process_start_time_seconds`                                                                                            |

For the motion-events per hour, use a bar-chart with the query-option "Min interval" set to `1h`, so that every bar shows exactly one hour.
