# HelpDesk API Design Conventions

**Document:** API Conventions  
**Scope:** Administrative API  
**Base route:** `/api/admin`  
**Purpose:** Establish consistent API design, consumption, documentation, and response conventions across HelpDesk.

---

# 1. General API Conventions

| Convention            | Standard                      |
| --------------------- | ----------------------------- |
| Base route            | `/api/admin`                  |
| Resource naming       | Plural nouns                  |
| URL casing            | kebab-case for compound names |
| HTTP methods          | GET, POST, PUT, PATCH, DELETE |
| Resource identifiers  | camelCase route parameters    |
| Query parameters      | camelCase                     |
| Request content type  | application/json              |
| Response content type | application/json              |
| Success response      | ApiResponse<T>                |
| Error response        | Standardized Problem Details  |
| API documentation     | OpenAPI / Swagger             |

## HTTP Methods

| Method | Purpose                                |
| ------ | -------------------------------------- |
| GET    | Retrieve resources                     |
| POST   | Create resources or execute operations |
| PUT    | Replace or update a resource           |
| PATCH  | Partially update a resource            |
| DELETE | Delete a resource                      |

## Standard Success Response

All successful responses returning content should follow the existing `ApiResponse<T>` contract.

Representative example:

```json
{
  "message": "string",
  "time": "2026-12-13T13:07:32.415Z",
  "data": {
    "userAccountData": {
      "userId": "GUID",
      "userName": "string",
      "email": "string",
      "timeZoneId": "GUID",
      "timeZone": "string",
      "preferredLanguageId": "GUID",
      "preferredLanguage": "string",
      "roles": ["string"],
      "mustResetPassword": true,
      "rowVersion": "string",
      "employee": {
        "employeeId": "GUID",
        "employeeNumber": "string",
        "fullEnName": "string",
        "fullArName": "string",
        "jobTitle": "string",
        "departmentId": "GUID",
        "department": "string",
        "sectorId": "GUID",
        "sector": "string",
        "countryId": "GUID",
        "country": "string",
        "rowVersion": "string"
      }
    }
  }
}
```

The `data` property contains the endpoint-specific response DTO.

Notice the both user and employee have `rowVersion` used to update the record

## Standard Error Response

Errors should follow the agreed Problem Details contract.

Validation error example:

```json
{
  "type": "about:blank",
  "title": "Validation failed",
  "status": 400,
  "detail": "The supplied request contains invalid values.",
  "instance": "/api/admin/users",
  "errors": {
    "email": ["Email address is required."],
    "userName": ["Username must contain at least 3 characters."]
  },
  "traceId": "trace-id"
}
```

## HTTP Status Codes

| Status | Description                                   |
| ------ | --------------------------------------------- |
| 200    | Successful operation                          |
| 201    | Resource successfully created                 |
| 204    | Successful operation without response content |
| 400    | Invalid request                               |
| 401    | Unauthorized                                  |
| 403    | Forbidden                                     |
| 404    | Resource not found                            |
| 409    | Business conflict                             |
| 500    | Internal server error                         |

---

# 2. Module: Auth

Administrative authentication and password management operations.

## 2.1 Change User Password

**Endpoint**

```http
POST /api/admin/auth/users/{userId}/change-password
```

**Request body**

```json
{
  "currentPassword": "CurrentPassword123!",
  "newPassword": "NewPassword123!"
}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "message": "User password changed successfully."
  },
  "traceId": "trace-id"
}
```

## 2.2 Reset User Password

**Endpoint**

```http
POST /api/admin/auth/users/{userId}/reset-password
```

**Request body**

```json
{
  "newPassword": "TemporaryPassword123!"
}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "message": "User password reset successfully."
  },
  "traceId": "trace-id"
}
```

---

# 3. Module: Settings

User-specific settings management.

## 3.1 Retrieve User Setting

**Endpoint**

```http
GET /api/admin/users/{userId}/settings/{settingId}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "id": "GUID",
    "userId": "GUID",
    "settingId": "GUID",
    "name": "EmailNotifications",
    "value": true
  },
  "traceId": "trace-id"
}
```

## 3.2 Update User Setting

**Endpoint**

```http
POST /api/admin/users/{userId}/settings/{settingId}
```

**Request body**

```json
{
  "value": true
}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "id": "GUID",
    "settingId": "GUID",
    "value": true
  },
  "traceId": "trace-id"
}
```

## 3.3 Update User Property Setting

**Endpoint**

```http
PATCH /api/admin/users/{userId}/settings/{settingId}
```

**Request body**

```json
{
  "value": false
}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "id": "GUID",
    "settingId": "GUID",
    "value": false
  },
  "traceId": "trace-id"
}
```

---

# 4. Module: Tickets

Administrative ticket management.

## 4.1 Create Ticket

**Endpoint**

```http
POST /api/admin/tickets
```

**Request body**

```json
{
  "title": "Network connectivity issue",
  "description": "Unable to access the internal network.",
  "priority": "High",
  "departmentId": "GUID"
}
```

**Successful response — 201 Created**

```json
{
  "data": {
    "id": "GUID",
    "title": "Network connectivity issue",
    "status": "Open",
    "priority": "High",
    "departmentId": "GUID",
    "createdAt": "2026-12-13T10:00:00Z"
  },
  "traceId": "trace-id"
}
```

## 4.2 Retrieve All Tickets

**Endpoint**

```http
GET /api/admin/tickets
```

**Successful response — 200 OK**

```json
{
  "data": {
    "items": [
      {
        "id": "GUID",
        "title": "Network connectivity issue",
        "status": "Open",
        "priority": "High",
        "assignedTo": null
      },
      {
        "id": "GUID",
        "title": "Email configuration",
        "status": "InProgress",
        "priority": "Medium",
        "assignedTo": "GUID"
      }
    ],
    "page": 1,
    "pageSize": 20,
    "totalCount": 2,
    "totalPages": 1
  },
  "traceId": "trace-id"
}
```

## 4.3 Retrieve Assigned Tickets

**Endpoint**

```http
GET /api/admin/tickets/assigned
```

Returns tickets assigned to the currently authenticated administrator.

**Successful response — 200 OK**

```json
{
  "data": {
    "items": [
      {
        "id": "GUID",
        "title": "Network connectivity issue",
        "status": "Open",
        "priority": "High"
      }
    ],
    "page": 1,
    "pageSize": 20,
    "totalCount": 1,
    "totalPages": 1
  },
  "traceId": "trace-id"
}
```

## 4.4 Retrieve User Tickets

**Endpoint**

```http
GET /api/admin/users/{userId}/tickets
```

**Successful response — 200 OK**

Returns a paginated collection of tickets associated with the specified user.

## 4.5 Update User Ticket

**Endpoint**

```http
PUT /api/admin/users/{userId}/tickets/{ticketId}
```

**Request body**

```json
{
  "title": "Updated network connectivity issue",
  "description": "Updated ticket description.",
  "priority": "Critical"
}
```

**Successful response — 200 OK**

Returns the updated ticket representation.

## 4.6 Delete User Ticket

**Endpoint**

```http
DELETE /api/admin/users/{userId}/tickets/{ticketId}
```

**Successful response — 204 No Content**

No response body.

## 4.7 Assign Ticket to User

**Endpoint**

```http
PUT /api/admin/tickets/{ticketId}/assignee
```

**Request body**

```json
{
  "userId": "GUID"
}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "ticketId": "GUID",
    "userId": "GUID",
    "message": "Ticket assigned successfully."
  },
  "traceId": "trace-id"
}
```

---

# 5. Ticket Filtering, Sorting and Pagination

Collection endpoints must support composable query parameters.

## 5.1 Pagination

```http
GET /api/admin/tickets?page=1&pageSize=20
```

Parameters:

| Parameter | Description                |
| --------- | -------------------------- |
| page      | Requested page number      |
| pageSize  | Number of records per page |

## 5.2 Filtering

| Filter        | Example                      |
| ------------- | ---------------------------- |
| Status        | `?status=Open`               |
| Priority      | `?priority=High`             |
| Assigned user | `?assignedTo={userId}`       |
| Department    | `?department={departmentId}` |
| Search term   | `?search=network`            |

## 5.3 Sorting

```http
GET /api/admin/tickets?sortBy=createdAt&sortOrder=desc
```

Supported sort orders:

- `asc`
- `desc`

Sorting properties must be explicitly supported by the API.

## 5.4 Composable Query Filtering

Example 1:

```http
GET /api/admin/tickets?status=Open&priority=High&page=1&pageSize=20
```

Example 2:

```http
GET /api/admin/tickets?status=Open&priority=High&department=5&page=1&pageSize=20&sortBy=createdAt&sortOrder=desc&search=network
```

All supplied filters are combined using AND semantics unless explicitly documented otherwise.

---

# 6. Module: Users

Administrative user account management.

## 6.1 Create User

**Endpoint**

```http
POST /api/admin/users
```

**Request body**

```json
{
  "userName": "john.smith",
  "email": "john@example.com",
  "firstName": "John",
  "lastName": "Smith",
  "departmentId": "GUID",
  "roleId": "GUID"
}
```

**Successful response — 201 Created**

```json
{
  "data": {
    "id": "GUID",
    "userName": "john.smith",
    "email": "john@example.com",
    "firstName": "John",
    "lastName": "Smith",
    "isActive": true
  },
  "traceId": "trace-id"
}
```

## 6.2 Retrieve All Users

**Endpoint**

```http
GET /api/admin/users
```

**Successful response — 200 OK**

```json
{
  "data": {
    "items": [
      {
        "id": "GUID",
        "userName": "john.smith",
        "email": "john@example.com",
        "status": "Active",
        "role": "Admin",
        "departmentId": "GUID"
      }
    ],
    "page": 1,
    "pageSize": 20,
    "totalCount": 1,
    "totalPages": 1
  },
  "traceId": "trace-id"
}
```

## 6.3 Retrieve User

**Endpoint**

```http
GET /api/admin/users/{userId}
```

**Successful response — 200 OK**

```json
{
  "data": {
    "id": "GUID",
    "userName": "john.smith",
    "email": "john@example.com",
    "firstName": "John",
    "lastName": "Smith",
    "status": "Active",
    "departmentId": "GUID",
    "branchId": "GUID",
    "sectorId": "GUID"
  },
  "traceId": "trace-id"
}
```

## 6.4 Update User

**Endpoint**

```http
PUT /api/admin/users/{userId}
```

**Request body**

```json
{
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@example.com",
  "departmentId": "GUID",
  "branchId": "GUID",
  "sectorId": "GUID"
}
```

**Successful response — 200 OK**

Returns the updated user representation.

## 6.5 Delete User

**Endpoint**

```http
DELETE /api/admin/users/{userId}
```

**Successful response — 204 No Content**

No response body.

---

# 7. User Filtering, Sorting and Pagination

## 7.1 Pagination

```http
GET /api/admin/users?page=1&pageSize=20
```

## 7.2 Filtering

| Filter       | Example                      |
| ------------ | ---------------------------- |
| Status       | `?status=Active`             |
| Role         | `?role=Admin`                |
| Department   | `?department={departmentId}` |
| Search term  | `?search=john`               |
| Availability | `?availability=available`    |
| Branch       | `?branch={branchId}`         |
| Sector       | `?sector={sectorId}`         |

## 7.3 Sorting

```http
GET /api/admin/users?sortBy=createdAt&sortOrder=desc
```

Supported sort orders:

- `asc`
- `desc`

## 7.4 Multiple Query Parameters

```http
GET /api/admin/users?status=Active&role=Admin&department={departmentId}&sortBy=createdAt&sortOrder=desc&search=john
```

## 7.5 Composable Query Filtering

Example 1:

```http
GET /api/admin/users?status=Active&role=Admin&page=1&pageSize=20
```

Example 2:

```http
GET /api/admin/users?status=Active&role=Admin&department=5&page=1&pageSize=20&sortBy=createdAt&sortOrder=desc&search=john
```

All supplied filters are combined using AND semantics unless explicitly documented otherwise.

---

# 8. API Design Rules

1. Resource-oriented URLs are preferred over action-oriented URLs.
2. HTTP methods communicate the operation being performed.
3. Nested resources represent meaningful resource relationships.
4. Business commands may use explicit action subresources.
5. Collection endpoints should support pagination.
6. Filtering and sorting should be composable.
7. Sorting properties must be explicitly whitelisted.
8. Request and response DTOs must remain independent of database entities.
9. Every endpoint must document its authorization requirements.
10. Every endpoint must document its success and applicable error responses.
11. Successful response bodies must follow `ApiResponse<T>`, except for operations explicitly returning `204 No Content`.
12. Query parameters must have documented defaults, validation rules and supported values.
13. PUT represents a complete update of the endpoint's defined editable representation; PATCH represents partial modification.
14. API contracts must be designed from the consumer's perspective, independently of internal handler and domain implementation details.

---

# 9. Guiding Philosophy

**Predictable APIs. Predictable experiences.**

HelpDesk APIs should be intuitive to consume without requiring knowledge of their internal implementation.

Every endpoint must clearly communicate:

- What resource is being accessed?
- What operation is being performed?
- What information is required?
- What information is returned?
- What authorization is required?
- What outcomes and errors should the consumer expect?

The API contract is a shared agreement between the backend and its consumers.

Consistency is more important than introducing unnecessary abstractions or complexity.

**This document is the reference standard for all existing and future HelpDesk API endpoints.**
