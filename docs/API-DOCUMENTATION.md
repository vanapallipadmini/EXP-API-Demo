# API Documentation

## EXP.API (Azure Functions)

Base URL: `https://func-expapi-{env}.azurewebsites.net/api`

### Authentication

All endpoints (except `/health`) require a Bearer token in the Authorization header:

```
Authorization: Bearer <access_token>
```

### Endpoints

#### POST /data/process

Process data through the system pipeline.

**Request Body:**
```json
{
  "operationType": "string",
  "dataType": "string",
  "dataId": "string (optional)",
  "payload": {},
  "correlationId": "string (optional)",
  "persistToBlob": false
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "data": {},
  "correlationId": "string",
  "processedAt": "2024-01-01T00:00:00Z"
}
```

#### GET /data/{id}

Retrieve data by ID.

**Response (200 OK):**
```json
{
  "success": true,
  "data": {},
  "correlationId": "string",
  "processedAt": "2024-01-01T00:00:00Z"
}
```

#### GET /health

Health check endpoint (no authentication required).

**Response (200 OK):**
```json
{
  "status": "healthy",
  "timestamp": "2024-01-01T00:00:00Z"
}
```

---

## System.API (ASP.NET Core)

Base URL: `https://app-expapi-{env}.azurewebsites.net`

Swagger UI: `https://app-expapi-{env}.azurewebsites.net/swagger` (dev only)

### Authentication

JWT Bearer token required for all endpoints except `/health`:

```
Authorization: Bearer <jwt_token>
```

### Endpoints

#### GET /api/systemdata/{id}

Get system data by ID.

**Response (200 OK):**
```json
{
  "id": "string",
  "dataType": "string",
  "status": "string",
  "result": {},
  "correlationId": "string",
  "processedAt": "2024-01-01T00:00:00Z"
}
```

#### POST /api/systemdata/process

Process system data.

**Request Body:**
```json
{
  "dataType": "string",
  "payload": {},
  "correlationId": "string (optional)"
}
```

**Response (200 OK):**
```json
{
  "id": "string",
  "dataType": "string",
  "status": "Processed",
  "result": {},
  "correlationId": "string",
  "processedAt": "2024-01-01T00:00:00Z"
}
```

#### GET /api/systemdata/health

Health check (no authentication required).

**Response (200 OK):**
```json
{
  "status": "healthy",
  "service": "System API",
  "timestamp": "2024-01-01T00:00:00Z"
}
```

### Error Responses

All APIs return errors in this format:

```json
{
  "errorCode": "string",
  "message": "string",
  "details": "string (optional)",
  "timestamp": "2024-01-01T00:00:00Z",
  "traceId": "string (optional)"
}
```

| HTTP Status | Error Code | Description |
|-------------|------------|-------------|
| 400 | BAD_REQUEST | Invalid request |
| 401 | UNAUTHORIZED | Missing or invalid token |
| 403 | FORBIDDEN | Insufficient permissions |
| 404 | NOT_FOUND | Resource not found |
| 500 | INTERNAL_ERROR | Server error |
