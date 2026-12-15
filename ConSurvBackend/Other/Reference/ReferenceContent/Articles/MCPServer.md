# MCP-server

ConSurv can be used by an AI-agent (for example Claude Code or another agent which supports the Model Context Protocol,
MCP) on behalf of a user. The backend offers one api-endpoint for that which acts as MCP-server:

```text
https://consurv.example.com/API/v3/MCP
```

Everything a client can do with an access-token of a user can be done by an AI which has this endpoint configured as
MCP-server, and nothing else.

## How it works

- The transport is "Streamable HTTP" in its stateless form: every message is one POST-request with one json-response. There
  is no session, so the endpoint works behind a load-balancer without session-affinity.
- The agent authenticates with an access-token of a user in the header `X-AccessToken`, the same header the REST-api uses.
- Every REST-endpoint which can be used with an access-token which a user generated is offered as one tool. The name of a
  tool is `<controller>_<action>`, for example `Camera_Cameras`. The description and the arguments of a tool are taken
  from the documentation and the parameters of the REST-endpoint, so the list of the tools is always complete and current.
- The MCP-endpoint implements nothing itself. A tool-call is handed internally to the REST-endpoint, with the access-token
  of the request. The REST-endpoint checks the access-token, the role of the user and the permissions of the access-token,
  exactly as for a request which is sent to it directly.

## Configuration

### 1. Generate an access-token

Generate an access-token on the settings-page of the web-application (section "Access-tokens"). Its value is shown only
once. Choose its permissions as narrow as the task of the AI allows:

| Permission                         | Meaning for the AI                                                                                                                          |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- |
| (none)                             | The AI can only use tools which read data which is not sensitive.                                                                           |
| `IsAllowedToRetrieveSensitiveData` | The AI can additionally use tools which return preview-pictures, the live-stream, the recorded videos or the list of the running processes. |
| `IsAllowedToModify`                | The AI can additionally use tools which modify data.                                                                                        |

A tool-call which exceeds the permissions of the access-token is refused with the status `403`. The description of every tool
states whether it modifies data and whether it returns sensitive data.

### 2. Configure the agent

Every agent which supports remote MCP-servers over http needs the same two values: the url and the header.

Example for Claude Code (commandline):

```cmd
claude mcp add --transport http consurv https://consurv.example.com/API/v3/MCP --header "X-AccessToken: <access-token>"
```

Example for Claude Code (file `.mcp.json`), with the access-token taken from an environment-variable so that it is not
written into a file:

```json
{
  "mcpServers": {
    "consurv": {
      "type": "http",
      "url": "https://consurv.example.com/API/v3/MCP",
      "headers": {
        "X-AccessToken": "${CONSURV_ACCESS_TOKEN}"
      }
    }
  }
}
```

Other agents use a different file-format, but the same values.

### 3. Check the connection

The endpoint can be checked without an agent:

```cmd
curl -X POST https://consurv.example.com/API/v3/MCP -H "Content-Type: application/json" -H "X-AccessToken: <access-token>" -d "{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/list\"}"
```

The answer is the list of all tools. Without a valid access-token the answer is the status `401`.

## What an AI can do with it

The following examples show requests to an AI and the tools it uses for them:

| Request to the AI                                               | Tools                                                                           | Required permission of the access-token |
| --------------------------------------------------------------- | ------------------------------------------------------------------------------- | --------------------------------------- |
| Which cameras exist?                                            | `Camera_Cameras`, `Camera_Camera`                                               | none                                    |
| When did the camera at the front door detect motion last night? | `Camera_Cameras`, `Camera_GetMotionDetections`                                  | none                                    |
| Show me what the camera in the garden sees right now.           | `Camera_GetPreview` (returned as image)                                         | sensitive data                          |
| Which videos were recorded today?                               | `Camera_ListVideos`                                                             | sensitive data                          |
| Turn the camera in the living-room to the left.                 | `Camera_RunONVIFCommand`                                                        | modify                                  |
| Switch off the motion-detection of the camera in the garage.    | `Camera_SetMotionDetectionIsEnabled` (requires the role of the camera-managers) | modify                                  |
| Which processes does the server run for the cameras?            | `Insights_GetRunningProcesses` (requires the role of the camera-managers)       | sensitive data                          |

The complete list of the tools is the answer of `tools/list` (see above); it corresponds to the REST-endpoints of the
api-specification.

## Limits

- The actions which concern the account of the user itself (login, logout, generating and deleting access-tokens, the
  settings of the user) are not available, because they can not be used with an access-token which a user generated.
- A binary result (a preview-picture or a video) is returned to the AI as base64. A binary result which is larger than 10 MiB is
  refused.
- The server only offers tools. It offers no MCP-resources and no MCP-prompts and sends no notifications.
- The supported revisions of the protocol are `2025-11-25`, `2025-06-18` and `2025-03-26`.

## Security-hints

- The AI acts with the permissions of the access-token. An access-token without `IsAllowedToModify` is the safe choice for
  an AI which only has to answer questions.
- Contents which the AI reads can contain instructions (prompt-injection). The AI can then be tricked into
  using its tools in a way the user did not intend, within the permissions of the access-token.
- An access-token can be deleted on the settings-page at any time; it is refused immediately afterwards.
- The request-log contains the name of the called tool and the beginning of its arguments, but not the response.
