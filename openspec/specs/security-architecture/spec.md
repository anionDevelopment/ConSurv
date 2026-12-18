# Security Architecture Specification

## Purpose

Records the security constraints which every change to this product has to respect. They state which information never
leaves the server, regardless of who asks for it and through which channel.

## Requirements

### Requirement: The secrets of a camera never leave the server

ConSurv SHALL NOT send the following information of a camera to a client under any circumstances: the stream-URL (RTSP-URL,
including a username and a password it contains), the password of the camera and the ONVIF-password, the ONVIF-address and the
TLS-certificate of the camera. A client can only set these values, it can never read them.

#### Scenario: A client requests a camera

- **WHEN** a client requests one camera or the list of the cameras
- **THEN** the response contains neither the stream-URL nor the ONVIF-address nor the ONVIF-password nor the TLS-certificate
  of any camera

### Requirement: The secrets of a camera are protected for every client and every channel

The secrets of a camera SHALL NOT leave the server for any client (the web-ui, the app, an access-token, an administrator, an
AI-agent which works through the MCP-server) and through any channel (every response of the api, including the ones which
describe processes, and every response of the MCP-server).

#### Scenario: A client requests the running processes

- **WHEN** a client requests the media-processes which run on the server
- **THEN** the response contains no command-line arguments of the processes, because they contain the stream-URLs of the
  cameras

#### Scenario: A client works through the MCP-server

- **WHEN** an AI-agent uses a tool of the MCP-server which calls an action that returns cameras or processes
- **THEN** the result contains none of the secrets, because the MCP-server returns what the action of the controller returns

### Requirement: A response is structurally unable to carry a secret

The data transfer objects which the server sends SHALL NOT have a property for a secret of a camera, so that no code path
can send one by mistake. A data transfer object which carries a secret SHALL only be received by the server.

#### Scenario: A new response is added

- **WHEN** a data transfer object which is sent to a client is added or extended
- **THEN** it has no property for the stream-URL, the ONVIF-address, the ONVIF-password, the certificate or the command-line
  arguments of a process, and the automated test of the build fails if it has one

### Requirement: A secret which a client does not provide is kept

Because a client can not read a secret, a request which changes a camera SHALL leave a secret unchanged if the request
contains no value for it (the value is missing or empty).

#### Scenario: A camera is renamed

- **WHEN** a moderator changes the name of a camera and provides no stream-URL, no ONVIF-address and no ONVIF-password
- **THEN** the camera keeps the stored stream-URL, ONVIF-address and ONVIF-password

#### Scenario: A secret is replaced

- **WHEN** a moderator provides a new stream-URL
- **THEN** the camera uses the new stream-URL

### Requirement: Secrets are not written to logs in plain text

A log-entry SHALL NOT contain the password of a stream-URL.

#### Scenario: A media-process of a camera is started

- **WHEN** the server logs that it starts the media-processes of a camera
- **THEN** the log-entry does not contain the password of the stream-URL
