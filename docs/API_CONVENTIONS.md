# HelpDesk API Endpoint Conventions

## Purpose

All HelpDesk API endpoints must follow a consistent HTTP contract covering routing, authorization, request handling, response types, and OpenAPI documentation.

The objective is to provide predictable API behavior for frontend consumers, external integrations, developers, and automated agents.

## 1. Endpoint Definition

Every endpoint must explicitly declare:

- HTTP method and route.
- Required authorization policy.
- Documented success response.
- Documented authentication failure (`401`).
- Documented authorization failure (`403`).

Example:

```csharp
[HttpPut("{userId:guid}/update")]
[Authorize(Policy = ApiPolicies.UpdateUsers)]

[ProducesResponseType<ApiResponse<UpdateUserAccountResponse>>(
    statusCode: StatusCodes.Status200OK,
    contentType: ApiContentTypes.ApplicationJson,
    Description = ApiEndpointsDescriptions.UpdateUserAccount)]

[ProducesResponseType(
    typeof(ProblemDetails),
    statusCode: StatusCodes.Status401Unauthorized,
    contentType: ApiContentTypes.ApplicationProblemJson)]

[ProducesResponseType(
    typeof(ProblemDetails),
    statusCode: StatusCodes.Status403Forbidden,
    contentType: ApiContentTypes.ApplicationProblemJson)]
```

## 2. Success Responses

- Success responses must use the appropriate `ApiResponse<T>` type.
- Response DTOs must be explicit and operation-specific where appropriate.
- Response messages must describe the actual operation.
- Response timestamps must follow the established HelpDesk response convention.
- HTTP status codes must reflect the operation's semantics.

Examples:

| Operation |                                       HTTP status |
| --------- | ------------------------------------------------: |
| Retrieve  |                                            200 OK |
| Create    |                                       201 Created |
| Update    |                                            200 OK |
| Delete    | 204 No Content, when no response body is required |

## 3. Error Responses

Authentication and authorization failures must be documented explicitly.

| HTTP status | Response type    | Meaning                  |
| ----------- | ---------------- | ------------------------ |
| 401         | `ProblemDetails` | Authentication challenge |
| 403         | `ProblemDetails` | Authorization forbidden  |

Runtime error responses must follow the established HelpDesk ProblemDetails conventions, including trace and correlation information where applicable.

Use `ApiContentTypes.ApplicationProblemJson` for ProblemDetails responses.

## 4. Authorization

- Every protected endpoint must declare its authorization policy explicitly.
- Policy names must come from the centralized `ApiPolicies` catalog.
- Authorization policies must evaluate the effective permissions granted through the role-permission-module matrix.
- Handlers must not replace endpoint authorization with scattered role checks.
- Resource-level access restrictions and data filtering must still be enforced server-side.

## 5. Request and Application Boundaries

- Bind route parameters using `[FromRoute]`.
- Bind request payloads using `[FromBody]`.
- Resolve application handlers using `[FromServices]`.
- Pass `CancellationToken` through the application execution path.
- Controllers must map HTTP requests to application commands or queries.
- Business rules and persistence logic belong in their respective application and infrastructure layers.

## 6. OpenAPI Documentation

Every endpoint must document its expected success and relevant failure responses.

- Use strongly typed `ProducesResponseType<T>` declarations for success responses.
- Use `ProblemDetails` for documented authentication and authorization failures.
- Provide meaningful endpoint descriptions through `ApiEndpointsDescriptions`.
- Ensure documented content types match actual runtime responses.
- Keep request and response DTO schemas accurate.

## 7. Consistency Rule

New endpoints and modifications to existing endpoints must preserve these conventions.

Avoid introducing endpoint-specific response envelopes, undocumented status codes, inconsistent error formats, or duplicated authorization policy definitions without an explicit architectural reason.
