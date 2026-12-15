# Proposal

## Why

A user of ConSurv wants to work with their cameras through an AI-agent instead of only through the web-UI. The Model Context Protocol (MCP) is the common
standard of such agents. A user can already generate access-tokens with restricted permissions, so the backend only has to
make everything which is possible with such an access-token available to an AI.

## What Changes

- The backend-codeunit `ConSurvBackend` gets an MCP-controller: one api-endpoint (`/API/v3/MCP`) which acts as MCP-server
  (stateless Streamable-HTTP-transport, tools only). No new codeunit and no new dependency is created.
- The MCP-endpoint is authorized by the access-token of a user, sent in the existing header.
- Every api-endpoint which can be used with an access-token which a user generated is offered as tool. The tools are derived
  from the declaration of the controller-actions, so nothing has to be maintained per tool.
- The MCP-endpoint only delegates a tool-call internally to the controller-endpoint. The authentication, the role-check and
  the check of the permissions of the access-token are done there, by the existing middlewares.
- The MCP-endpoint is documented in a reference-article of the backend-codeunit.

## Capabilities

### New Capabilities

- `mcp-server`: The MCP-endpoint of the backend: transport, authorization by access-token, the rule which api-endpoints are
  offered as tools, the delegation to the controller-endpoints and the representation of the results.

### Modified Capabilities

None.

## Impact

- Code: new folder `ConSurvBackend/ConSurvBackend/MCP`, new `Controller/MCPController.cs`, registration in `Program.cs`, an
  overload in the authentication-middleware, new testcases in `ConSurvBackendTests`.
- API: new route `/API/v3/MCP`. The REST-api and the generated frontend-client are unchanged.
- Documentation: new article `MCPServer.md` in the reference of the backend-codeunit, feature-list in
  `Other/Reference/Reference.md`, changelog.
