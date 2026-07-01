# Event Management API

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-0A7E8C)
![Security](https://img.shields.io/badge/Auth-JWT%20%2B%20Refresh%20Token-2E7D32)
![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Logging](https://img.shields.io/badge/Logging-Serilog-1F6FEB)

API REST para gestion de eventos con autenticacion JWT, control de acceso por roles y arquitectura por capas basada en Clean Architecture.

## Tabla de Contenido

- [Vision General](#vision-general)
- [Stack Tecnologico](#stack-tecnologico)
- [Arquitectura (Clean Architecture)](#arquitectura-clean-architecture)
- [Patrones y Principios Implementados](#patrones-y-principios-implementados)
- [Seguridad Implementada](#seguridad-implementada)
- [Modelo de Identidad y Autorizacion (BD)](#modelo-de-identidad-y-autorizacion-bd)
- [Modelo de Dominio (Eventos)](#modelo-de-dominio-eventos)
- [Endpoints Principales](#endpoints-principales)
- [Ejemplos de Uso (curl)](#ejemplos-de-uso-curl)
- [Estructura del Repositorio](#estructura-del-repositorio)
- [Como ejecutar localmente](#como-ejecutar-localmente)
- [Configuracion](#configuracion)
- [Variables de Entorno Recomendadas](#variables-de-entorno-recomendadas)
- [Observabilidad](#observabilidad)
- [Pruebas](#pruebas)
- [Troubleshooting](#troubleshooting)
- [Estado Tecnico y Mejoras Sugeridas](#estado-tecnico-y-mejoras-sugeridas)
- [English Summary](#english-summary)

## Vision General

Este proyecto implementa un backend en .NET 8 para:

- Autenticacion de usuarios con JWT + Refresh Tokens.
- Gestion de eventos (consulta, creacion, actualizacion, eliminacion).
- Registro de usuarios a eventos.
- Estadisticas por evento para administradores.

La solucion esta organizada en capas para separar responsabilidades y mantener bajo acoplamiento.

## Stack Tecnologico

- .NET 8 (ASP.NET Core Web API)
- Entity Framework Core 8 + SQL Server
- JWT Bearer Authentication
- AutoMapper
- FluentValidation (estructura preparada)
- Serilog (console + archivos)
- Swagger / OpenAPI
- xUnit (proyectos de pruebas)

## Arquitectura (Clean Architecture)

Capas de la solucion:

- `EventManagement.Api`: controllers, configuracion HTTP, middleware, Swagger, autenticacion.
- `EventManagement.Application`: casos de uso, DTOs, servicios, mapeos y resultados de operacion.
- `EventManagement.Domain`: entidades, enums, interfaces de repositorio y reglas de negocio.
- `EventManagement.Infrastructure`: EF Core DbContext, repositorios, Unit of Work, migraciones y persistencia.
- `EventManagement.SharedKernel`: componentes compartidos transversales.

### Diagrama de capas

```mermaid
flowchart LR
    UI[Clientes: Frontend / Postman / Swagger] --> API[EventManagement.Api]
    API --> APP[EventManagement.Application]
    APP --> DOM[EventManagement.Domain]
    APP --> INF[EventManagement.Infrastructure]
    INF --> DB[(SQL Server)]

    DOM -. contratos .-> INF
```

## Patrones y Principios Implementados

### Patrones

- Repository Pattern: acceso a datos encapsulado por repositorios genericos y especificos.
- Unit of Work: coordinacion de transacciones y SaveChanges centralizado.
- Dependency Injection: composicion de servicios por interfaces en contenedor.
- Result Pattern (`OperationResult<T>`): respuestas consistentes con estado HTTP y mensaje.
- DTO + AutoMapper: separacion entre modelo de dominio y contratos de API.

### SOLID aplicado

- S (Single Responsibility): controllers delegan logica en servicios de aplicacion.
- O (Open/Closed): la capa Application trabaja contra abstracciones (`IUnitOfWork`, repositorios).
- L (Liskov): servicios y repositorios se consumen por interfaces sin romper contratos.
- I (Interface Segregation): contratos separados por agregado/repositorio.
- D (Dependency Inversion): capas superiores dependen de interfaces del dominio, no de implementaciones concretas.

### Buenas practicas

- Separacion clara por capas (API, Application, Domain, Infrastructure).
- Soporte de `CancellationToken` en operaciones async.
- Logging estructurado con Serilog.
- Health checks (`/health`, `/health/live`, `/health/ready`).
- Configuracion centralizada por `appsettings`.
- BaseEntity comun con metadatos (`CreatedAt`, `UpdatedAt`, `IsDeleted`, `RowVersion`).

## Seguridad Implementada

- Autenticacion JWT Bearer con validacion de:
  - `Issuer`
  - `Audience`
  - `Lifetime`
  - `SigningKey`
- Autorizacion por roles con `[Authorize(Roles = "...")]`.
- Password hashing con BCrypt (`BCrypt.Net-Core`).
- Refresh Tokens persistidos en base de datos.
- CORS configurado para frontend local.
- Swagger con esquema de seguridad `Bearer` para pruebas autenticadas.
- HTTPS redirection habilitada.

## Modelo de Identidad y Autorizacion (BD)

La API implementa un modelo de identidad propio (no ASP.NET Identity) con usuarios, roles y tokens de refresco.

```mermaid
erDiagram
    USERS ||--o{ USERROLES : has
    ROLES ||--o{ USERROLES : grants
    USERS ||--o{ REFRESHTOKENS : owns

    USERS {
        uniqueidentifier Id PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Email
        nvarchar PasswordHash
        bit IsActive
        datetime2 CreatedAt
        varbinary RowVersion
    }

    ROLES {
        uniqueidentifier Id PK
        nvarchar Name
        nvarchar Description
        datetime2 CreatedAt
    }

    USERROLES {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        uniqueidentifier RoleId FK
        datetime2 CreatedAt
    }

    REFRESHTOKENS {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        nvarchar Token
        datetime2 ExpiresAt
        datetime2 RevokedAt
    }
```

## Modelo de Dominio (Eventos)

```mermaid
erDiagram
    CATEGORIES ||--o{ EVENTS : classifies
    EVENTS ||--o{ REGISTRATIONS : receives
    USERS ||--o{ REGISTRATIONS : makes

    CATEGORIES {
        uniqueidentifier Id PK
        nvarchar Name
    }

    EVENTS {
        uniqueidentifier Id PK
        uniqueidentifier CategoryId FK
        nvarchar Title
        datetime2 StartDate
        datetime2 EndDate
        int Capacity
        int AvailableSeats
        int Status
    }

    REGISTRATIONS {
        uniqueidentifier Id PK
        uniqueidentifier EventId FK
        uniqueidentifier UserId FK
        datetime2 RegistrationDate
        int Status
    }
```

## Endpoints Principales

Base URL local (desarrollo):

- `https://localhost:<puerto>/api`

Autenticacion:

- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`

Eventos:

- `GET /api/events`
- `GET /api/events/{id}`
- `POST /api/events` (Admin)
- `PUT /api/events/{id}` (Admin)
- `DELETE /api/events/{id}` (Admin)
- `GET /api/events/{id}/statistics` (Admin)

Registros:

- `POST /api/registrations` (Admin, Usuario)
- `GET /api/registrations/me` (Autenticado)
- `DELETE /api/registrations/{id}` (Autenticado)
- `DELETE /api/registrations/admin/{registrationId}` (Admin)

Documentacion OpenAPI:

- `GET /swagger`

## Ejemplos de Uso (curl)

### 1. Login

```bash
curl -X POST "https://localhost:5001/api/auth/login" \
    -H "Content-Type: application/json" \
    -d '{
        "email": "admin@eventmanagement.com",
        "password": "Admin123*"
    }'
```

Respuesta esperada (ejemplo):

```json
{
    "success": true,
    "message": "Operacion exitosa",
    "data": {
        "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
        "refreshToken": "5f6f3f8d-2d77-4e48-8f2f-2f0db21f4f8e",
        "expiresIn": 3600,
        "user": {
            "id": "8f4f2ef9-8f91-4f7c-bf57-bf6f8e4bdc76",
            "firstName": "Admin",
            "lastName": "System",
            "email": "admin@eventmanagement.com",
            "role": "Admin"
        }
    }
}
```

### 2. Refresh token

```bash
curl -X POST "https://localhost:5001/api/auth/refresh" \
    -H "Content-Type: application/json" \
    -d '{
        "refreshToken": "5f6f3f8d-2d77-4e48-8f2f-2f0db21f4f8e"
    }'
```

### 3. Consumir endpoint protegido

```bash
curl -X GET "https://localhost:5001/api/registrations/me" \
    -H "Authorization: Bearer <ACCESS_TOKEN>"
```

### 4. Crear evento (solo Admin)

```bash
curl -X POST "https://localhost:5001/api/events" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer <ACCESS_TOKEN_ADMIN>" \
    -d '{
        "categoryId": "c8f2db9a-1a43-43d8-9d37-44f7e4d0a2f5",
        "title": "Clean Architecture Meetup",
        "description": "Evento tecnico sobre arquitectura de software",
        "location": "Lima, Peru",
        "startDate": "2026-08-15T18:00:00Z",
        "endDate": "2026-08-15T21:00:00Z",
        "capacity": 120,
        "availableSeats": 120,
        "status": 1
    }'
```

## Estructura del Repositorio

```text
src/
  EventManagement.Api/
  EventManagement.Application/
  EventManagement.Domain/
  EventManagement.Infrastructure/
  EventManagement.SharedKernel/
tests/
  EventManagement.UnitTests/
  EventManagement.IntegrationTests/
```

## Como ejecutar localmente

### Prerrequisitos

- .NET SDK 8
- SQL Server (ej. `SQLEXPRESS`)

### 1. Restaurar paquetes

```bash
dotnet restore EventManagement.sln
```

### 2. Aplicar migraciones

```bash
dotnet ef database update --project src/EventManagement.Infrastructure --startup-project src/EventManagement.Api
```

### 3. Ejecutar API

```bash
dotnet run --project src/EventManagement.Api
```

### 4. Abrir Swagger

- `https://localhost:<puerto>/swagger`

## Configuracion

Archivo principal:

- `src/EventManagement.Api/appsettings.json`

Variables clave:

- `ConnectionStrings:DefaultConnection`
- `Jwt:SecretKey`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpirationMinutes`
- `Jwt:RefreshTokenExpirationDays`

## Variables de Entorno Recomendadas

Aunque el proyecto usa `appsettings.json`, para ambientes reales se recomienda inyectar secretos por variables de entorno.

Archivo de referencia incluido en la raiz del repositorio:

- `.env.example`

Valores sugeridos:

- `ConnectionStrings__DefaultConnection`
- `Jwt__SecretKey`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__ExpirationMinutes`
- `Jwt__RefreshTokenExpirationDays`

Ejemplo en PowerShell:

```powershell
$env:ConnectionStrings__DefaultConnection="Server=localhost\\SQLEXPRESS;Database=EventManagementDb;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
$env:Jwt__SecretKey="replace-with-a-strong-64-char-secret"
$env:Jwt__Issuer="EventManagementAPI"
$env:Jwt__Audience="EventManagementClients"
$env:Jwt__ExpirationMinutes="15"
$env:Jwt__RefreshTokenExpirationDays="7"
dotnet run --project src/EventManagement.Api
```

## Observabilidad

- Logging con Serilog a:
  - Consola
  - Archivos rotativos en `src/EventManagement.Api/logs/`

## Pruebas

Proyectos disponibles:

- `tests/EventManagement.UnitTests`
- `tests/EventManagement.IntegrationTests`

Ejecucion:

```bash
dotnet test EventManagement.sln
```

## Troubleshooting

### Error de conexion SQL Server

Sintoma:

- `A network-related or instance-specific error occurred while establishing a connection to SQL Server`

Acciones:

1. Verificar que la instancia exista (`SQLEXPRESS` o la que uses).
2. Ajustar `ConnectionStrings:DefaultConnection` en `appsettings.json` o variable de entorno.
3. Confirmar que el servicio SQL Server este levantado.

### Error de JWT por clave invalida

Sintoma:

- `IDX10720` o errores de firma/token invalido.

Acciones:

1. Usar una `Jwt:SecretKey` larga y segura (32+ caracteres, idealmente 64).
2. Verificar que `Issuer` y `Audience` coincidan entre generacion y validacion.
3. Confirmar que el reloj del servidor no tenga desfase importante.

### CORS bloqueando el frontend

Sintoma:

- El navegador rechaza la peticion por politica CORS.

Acciones:

1. Revisar los orígenes permitidos en la politica `AllowFrontend`.
2. Confirmar que frontend y backend usen el protocolo correcto (`http` o `https`).
3. Evitar mezclar puertos no permitidos en la configuracion actual.

### dotnet ef no reconocido

Sintoma:

- `Could not execute because the specified command or file was not found`

Acciones:

1. Instalar la herramienta: `dotnet tool install --global dotnet-ef`
2. Cerrar y abrir terminal.
3. Reintentar migracion con startup project correcto.

## Estado Tecnico y Mejoras Sugeridas

El proyecto ya aplica buenas practicas de arquitectura y diseno. Como siguientes mejoras recomendadas:

- Completar reglas de FluentValidation y filtros globales de validacion.
- Implementar invalidacion completa de refresh tokens en logout.
- Activar versionado de API (la configuracion esta preparada y comentada).
- Endurecer politicas CORS para ambientes productivos.
- Mover secretos JWT a User Secrets / variables de entorno / Key Vault.

## English Summary

Event Management API is a .NET 8 backend built with Clean Architecture and SOLID principles.

- Architecture: API, Application, Domain, Infrastructure, SharedKernel.
- Security: JWT access tokens, refresh tokens, role-based authorization, BCrypt password hashing.
- Data: EF Core + SQL Server with a custom identity model (Users, Roles, UserRoles, RefreshTokens).
- Quality practices: dependency injection, repository + unit of work, consistent operation result model, health checks, structured logging with Serilog.

This codebase is designed for maintainability, scalability, and secure-by-default API development.

---

Proyecto orientado a mantenibilidad, escalabilidad y seguridad, con una base solida en Clean Architecture y principios SOLID.
