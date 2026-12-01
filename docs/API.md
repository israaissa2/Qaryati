# REST API

Base URL: http://localhost:8080/api/v1

## Resources

| Endpoint | Purpose |
|---|---|
| /auth/register | Register Reader |
| /auth/login | Obtain JWT |
| /auth/me | Current user |
| /auth/users/{userId}/role | Assign role |
| /villages | Village CRUD and search |
| /governorates | Governorate CRUD |
| /sources | Source CRUD |
| /villages/{id}/names | Village names |
| /villages/{id}/population | Population history |
| /villages/{id}/knowledge | Historical and cultural records |
| /villages/{id}/nearby-places | Geographic relationships |
| /geocoding/search | External location suggestions |
| /audit/{entityType}/{entityId} | Audit history |

Nested village records support CRUD and PUT
/{recordId}/review for verification.

## Authentication

POST /api/v1/auth/login

```json
{
  "email": "admin@qaryati.test",
  "password": "LOCAL_PASSWORD"
}
```

Use the returned accessToken:

    Authorization: Bearer YOUR_TOKEN

## Permissions

| Role | Responsibilities |
|---|---|
| Reader | Read public information |
| Editor | Create and update village information |
| Verifier | Verify or reject village records |
| Admin | Administration, deletion and audit history |

## Search

    GET /api/v1/villages?search=Nablus&page=1&pageSize=20&sortBy=name

Supports governorateId, search, page, pageSize,
sortBy and descending.

Updates and deletes require the current resource version.

## HTTP Status Codes

| Status | Meaning |
|---|---|
| 200 | Success |
| 201 | Created |
| 204 | Successful operation without body |
| 400 | Validation error |
| 401 | Unauthenticated |
| 403 | Forbidden |
| 404 | Resource not found |
| 409 | Conflict or stale version |
| 429 | Too many requests |
| 500 | Unexpected failure |
| 503 | External provider unavailable |

Errors use structured Problem Details responses.

Example:

```json
{
  "status": 409,
  "title": "Resource conflict",
  "detail": "The resource version is outdated."
}
```

## API Contract

The generated [OpenAPI specification](openapi.json)
contains endpoint definitions and available request and
response schemas.

Import this file into Apidog, or explore the running API
using Swagger UI:

http://localhost:8080/swagger/index.html
