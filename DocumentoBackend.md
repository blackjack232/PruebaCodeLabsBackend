# Software Design Document (SDD)

# Backend Specification

## Event Management System

**Versión:** 1.0

**Framework:** ASP.NET Core 8 Web API

**Lenguaje:** C# 12

**Base de Datos:** SQL Server 2022

---

# Tabla de Contenido

1. Introducción
2. Objetivos
3. Alcance
4. Contexto del Negocio
5. Actores
6. Casos de Uso
7. Requerimientos Funcionales
8. Requerimientos No Funcionales
9. Reglas del Negocio
10. Arquitectura General
11. Principios de Diseño
12. Patrones de Diseño
13. Clean Architecture
14. Organización de la Solución
15. Flujo General del Sistema

---

# 1. Introducción

## Objetivo

Este documento describe la arquitectura funcional y técnica del Backend del sistema **Event Management System**.

El Backend será desarrollado utilizando **ASP.NET Core 8 Web API**, siguiendo principios de arquitectura limpia y buenas prácticas de ingeniería de software.

El propósito de este documento es definir una guía única para el desarrollo del proyecto, garantizando:

- Escalabilidad.
- Mantenibilidad.
- Seguridad.
- Bajo acoplamiento.
- Alta cohesión.
- Facilidad para pruebas unitarias.
- Integración con el Frontend desarrollado en Next.js.

---

# 2. Objetivos

La API deberá permitir:

## Usuarios

- Consultar eventos disponibles.
- Consultar el detalle de un evento.
- Registrarse a un evento.
- Consultar sus inscripciones.
- Autenticarse.
- Cerrar sesión.

---

## Administradores

- Crear eventos.
- Editar eventos.
- Eliminar eventos.
- Consultar estadísticas.
- Consultar participantes.
- Gestionar eventos.

---

# 3. Alcance

El Backend será responsable de:

- Exponer una API REST.
- Gestionar autenticación.
- Gestionar autorización.
- Validar reglas de negocio.
- Persistir información.
- Administrar transacciones.
- Gestionar auditoría.
- Registrar eventos de logging.
- Exponer documentación Swagger.

El Backend **NO** será responsable de:

- Renderizar interfaces.
- Generar HTML.
- Gestionar estados visuales.

---

# 4. Contexto del Negocio

La organización realiza diferentes eventos.

Los visitantes podrán visualizar los eventos públicos disponibles.

Cuando un visitante desee asistir a un evento deberá autenticarse y diligenciar un formulario de inscripción.

El sistema almacenará toda la información necesaria para administrar la inscripción.

Los administradores podrán consultar en tiempo real las estadísticas de cada evento.

---

# 5. Actores

## Invitado

Puede:

- Consultar eventos.
- Ver detalle.

No puede:

- Registrarse.
- Consultar estadísticas.
- Crear eventos.

---

## Usuario

Puede:

- Autenticarse.
- Consultar eventos.
- Registrarse.
- Consultar sus registros.

---

## Administrador

Puede:

- Crear eventos.
- Editar eventos.
- Eliminar eventos.
- Consultar estadísticas.
- Consultar participantes.
- Gestionar eventos.

---

# 6. Casos de Uso

CU01

Consultar listado de eventos.

---

CU02

Consultar detalle del evento.

---

CU03

Buscar eventos.

---

CU04

Filtrar eventos.

---

CU05

Autenticarse.

---

CU06

Cerrar sesión.

---

CU07

Registrarse a un evento.

---

CU08

Consultar mis registros.

---

CU09

Crear evento.

---

CU10

Editar evento.

---

CU11

Eliminar evento.

---

CU12

Consultar estadísticas.

---

CU13

Consultar participantes.

---

# 7. Requerimientos Funcionales

RF01

La API deberá exponer el listado de eventos publicados.

RF02

La API deberá permitir consultar un evento por Id.

RF03

La API deberá permitir registrar usuarios en eventos.

RF04

La API deberá impedir registros duplicados.

RF05

La API deberá impedir registros cuando no existan cupos.

RF06

La API deberá autenticar mediante JWT.

RF07

La API deberá renovar automáticamente el Access Token mediante Refresh Token.

RF08

La API deberá permitir únicamente administradores en operaciones administrativas.

RF09

La API deberá calcular estadísticas del evento.

RF10

La API deberá exponer documentación Swagger.

---

# 8. Requerimientos No Funcionales

La API deberá ser:

- Escalable.
- Segura.
- Mantenible.
- Documentada.
- Versionada.
- Totalmente asíncrona.
- Preparada para contenerización mediante Docker.

---

# 9. Reglas del Negocio

RN01

Solo eventos publicados podrán visualizarse.

RN02

Un usuario únicamente podrá registrarse una vez por evento.

RN03

No se permitirá registrar usuarios cuando la capacidad del evento sea alcanzada.

RN04

Solo administradores podrán crear eventos.

RN05

Solo administradores podrán editar eventos.

RN06

Solo administradores podrán eliminar eventos.

RN07

Solo administradores podrán consultar estadísticas.

RN08

Todo usuario únicamente podrá consultar sus propias inscripciones.

RN09

Los eventos eliminados no deberán borrarse físicamente.

Se utilizará Soft Delete.

RN10

Toda modificación deberá registrarse mediante auditoría.

---

# 10. Arquitectura General

La solución estará basada en Clean Architecture.

```text
                    Clients

          Next.js / Swagger / Mobile

                     │

             ASP.NET Core API

                     │

        ┌────────────┴─────────────┐

        │      Application         │

        └────────────┬─────────────┘

                     │

                Domain Layer

                     │

        ┌────────────┴─────────────┐

        │     Infrastructure       │

        └────────────┬─────────────┘

                     │

                SQL Server
```

Dependencias:

```text
API

↓

Application

↓

Domain

Infrastructure

↓

Domain
```

La capa Domain nunca dependerá de ninguna otra capa.

---

# 11. Principios de Diseño

Todo el proyecto deberá seguir los principios SOLID.

## Single Responsibility Principle

Cada clase tendrá una única responsabilidad.

Ejemplos:

- Un Controller únicamente recibirá solicitudes HTTP.
- Un Repository únicamente accederá a datos.
- Un Service únicamente implementará reglas de negocio.

---

## Open/Closed Principle

Las clases deberán estar abiertas para extensión y cerradas para modificación.

Se favorecerá el uso de interfaces.

---

## Liskov Substitution Principle

Las implementaciones deberán poder sustituir a sus abstracciones sin modificar el comportamiento esperado.

---

## Interface Segregation Principle

Las interfaces deberán ser pequeñas y específicas.

Evitar interfaces gigantes.

---

## Dependency Inversion Principle

Toda dependencia deberá resolverse mediante abstracciones e Inyección de Dependencias.

Nunca instanciar implementaciones concretas directamente.

---

# 12. Patrones de Diseño

El proyecto utilizará los siguientes patrones:

- Repository Pattern
- Generic Repository
- Unit of Work
- DTO Pattern
- Operation Result Pattern
- Dependency Injection
- Factory Pattern (cuando sea necesario)
- Strategy Pattern (para lógica extensible)
- Specification Pattern (consultas complejas)
- Builder Pattern (objetos complejos si aplica)

No se implementarán patrones innecesarios.

Cada patrón deberá resolver un problema real.

---

# 13. Clean Architecture

La solución estará dividida en cuatro capas principales:

## Domain

Contendrá:

- Entidades.
- Interfaces.
- Enums.
- Value Objects.
- Constantes.
- Excepciones del dominio.

No tendrá referencias a Entity Framework, ASP.NET Core ni SQL Server.

---

## Application

Contendrá:

- Casos de uso.
- Servicios.
- DTOs.
- Interfaces.
- Validaciones.
- AutoMapper Profiles.
- OperationResult.
- Reglas de negocio.

---

## Infrastructure

Contendrá:

- Entity Framework Core.
- SQL Server.
- Repositories.
- Unit of Work.
- Identity.
- JWT.
- Logging.
- Servicios externos.

---

## API

Contendrá:

- Controllers.
- Middlewares.
- Swagger.
- Configuración.
- Versionado.
- Filtros.
- Health Checks.

---

# 14. Organización de la Solución

```text
src/

EventManagement.Api

EventManagement.Application

EventManagement.Domain

EventManagement.Infrastructure

EventManagement.SharedKernel

tests/

EventManagement.UnitTests

EventManagement.IntegrationTests
```

Cada proyecto tendrá una única responsabilidad y dependerá únicamente de las capas permitidas por Clean Architecture.

---

# 15. Flujo General del Sistema

### Consulta de Eventos

```text
Cliente
   │
   ▼
Controller
   │
   ▼
Application Service
   │
   ▼
Repository
   │
   ▼
SQL Server
   │
   ▼
Repository
   │
   ▼
Application Service
   │
   ▼
OperationResult<EventDto>
   │
   ▼
Controller
   │
   ▼
HTTP 200 OK
```

### Registro a un Evento

```text
Cliente
   │
   ▼
Controller
   │
   ▼
Validación DTO
   │
   ▼
Application Service
   │
   ▼
Validación de reglas de negocio
   │
   ▼
Repository
   │
   ▼
Unit of Work
   │
   ▼
Commit
   │
   ▼
OperationResult<RegistrationDto>
   │
   ▼
HTTP 201 Created
```

---

# 16. Principios Generales del Desarrollo

Todo el código deberá cumplir las siguientes reglas:

- Utilizar programación asíncrona (`async/await`) en operaciones de E/S.
- Evitar lógica de negocio en Controllers.
- Evitar acceso directo a Entity Framework desde la capa API.
- No exponer entidades del dominio en las respuestas HTTP.
- Utilizar DTOs para todas las entradas y salidas.
- Centralizar el manejo de excepciones mediante Middleware.
- Registrar logs estructurados con Serilog.
- Implementar pruebas unitarias para servicios y controladores.
- Mantener cobertura mínima del 80%.
- Documentar todos los endpoints mediante Swagger/OpenAPI.


# 17. Modelo del Dominio

## 17.1 Objetivo

El dominio representa el núcleo del negocio y contiene todas las reglas fundamentales del sistema.

La capa **Domain**:

- No dependerá de Entity Framework.
- No dependerá de ASP.NET Core.
- No dependerá de SQL Server.
- No dependerá de ninguna librería externa.

Únicamente contendrá lógica del negocio.

---

# 17.2 Entidades del Dominio

El sistema estará compuesto por las siguientes entidades:

```text
User

Role

UserRole

Event

Category

Registration

RefreshToken

AuditLog
```

---

# 17.3 Relaciones

```text
Category
     │
     │ 1
     │
     │ N
Event
     │
     │ 1
     │
     │ N
Registration
     │
     │ N
     │
     │ 1
User

User
 │
 │ N
 │
 │ N
Role

User
 │
 │ 1
 │
 │ N
RefreshToken
```

---

# 17.4 Entidad Base

Todas las entidades heredarán de BaseEntity.

```csharp
public abstract class BaseEntity
{
    public Guid Id { get; protected set; }

    public DateTime CreatedAt { get; protected set; }

    public DateTime? UpdatedAt { get; protected set; }

    public DateTime? DeletedAt { get; protected set; }

    public bool IsDeleted { get; protected set; }

    public byte[] RowVersion { get; protected set; } = default!;
}
```

---

# 17.5 Entity: User

Representa un usuario autenticado.

Propiedades

```text
Id

FirstName

LastName

Email

PasswordHash

Phone

IsActive

CreatedAt

UpdatedAt
```

Responsabilidades

- Mantener información del usuario.
- Gestionar activación.
- Gestionar credenciales.

No contendrá lógica de autenticación.

---

# 17.6 Entity: Role

```text
Id

Name

Description
```

Roles iniciales

```text
Administrator

User
```

---

# 17.7 Entity: Event

Representa un evento.

Propiedades

```text
Id

CategoryId

Title

Description

Location

StartDate

EndDate

Capacity

AvailableSeats

ImageUrl

Status

CreatedAt

UpdatedAt
```

Comportamientos

- Publish()
- Cancel()
- Update()
- HasAvailableSeats()
- RegisterParticipant()

---

# 17.8 Entity: Category

```text
Id

Name

Description
```

---

# 17.9 Entity: Registration

Representa una inscripción.

```text
Id

EventId

UserId

RegistrationDate

Status

Notes
```

Comportamientos

- Confirm()
- Cancel()
```

---

````markdown
# 17.10 Entity: RefreshToken

```text
Id

UserId

Token

ExpiresAt

RevokedAt

CreatedAt
```

---

# 17.11 Entity: AuditLog

```text
Id

UserId

Action

Entity

EntityId

OldValues

NewValues

CreatedAt
```

---

# 18. Enumeraciones

## EventStatus

```csharp
Draft

Published

Cancelled

Completed
```

---

## RegistrationStatus

```csharp
Pending

Confirmed

Cancelled

Attended

Absent
```

---

## UserRole

```csharp
Administrator

User
```

---

# 19. Application Layer

La capa Application implementará los casos de uso.

No conocerá Entity Framework.

No conocerá SQL Server.

Trabajará únicamente mediante interfaces.

---

# 20. DTO Pattern

Todas las entradas y salidas de la API utilizarán DTOs.

Nunca se expondrán entidades del dominio.

---

# DTOs de Autenticación

```text
LoginRequestDto

LoginResponseDto

RefreshTokenRequestDto

RefreshTokenResponseDto
```

---

# DTOs de Eventos

```text
CreateEventRequestDto

UpdateEventRequestDto

EventSummaryDto

EventDetailDto

EventStatisticsDto
```

---

# DTOs de Categorías

```text
CategoryDto

CreateCategoryDto

UpdateCategoryDto
```

---

# DTOs de Inscripciones

```text
CreateRegistrationRequestDto

RegistrationDto

RegistrationSummaryDto
```

---

# DTOs de Usuarios

```text
UserProfileDto

UserSummaryDto

UpdateUserDto
```

---

# 21. Operation Result Pattern

Toda respuesta del Application Layer utilizará OperationResult.

No se lanzarán excepciones para errores de negocio.

---

## Estructura

```csharp
public class OperationResult<T>
{
    public bool Success { get; init; }

    public string Message { get; init; } = string.Empty;

    public HttpStatusCode StatusCode { get; init; }

    public IEnumerable<string> Errors { get; init; } = [];

    public T? Data { get; init; }
}
```

---

Ejemplo

```text
Success

↓

Data

↓

Message

↓

StatusCode
```

---

Errores de negocio

```text
Evento lleno

Usuario ya registrado

Evento no encontrado

Usuario inactivo
```

No deberán lanzar Exception.

Deberán retornar OperationResult.

---

# 22. Servicios de Aplicación

Cada caso de uso tendrá un servicio.

```text
IAuthService

IEventService

IRegistrationService

ICategoryService

IStatisticsService

IUserService
```

Cada servicio implementará únicamente reglas del negocio.

Nunca acceso a datos.

---

# 23. Repository Pattern

El acceso a datos estará completamente desacoplado.

Los servicios nunca utilizarán DbContext.

Siempre utilizarán Repositories.

---

# 23.1 Generic Repository

```csharp
IRepository<TEntity>
```

Operaciones

```text
GetByIdAsync()

GetAllAsync()

AddAsync()

Update()

Delete()

ExistsAsync()
```

---

# 23.2 Event Repository

```csharp
IEventRepository
```

Métodos

```text
SearchAsync()

GetDetailAsync()

GetPublishedAsync()

GetStatisticsAsync()

HasAvailableSeatsAsync()

UpdateAvailableSeatsAsync()
```

---

# 23.3 Registration Repository

```text
ExistsRegistrationAsync()

CountByEventAsync()

GetByUserAsync()

GetByEventAsync()

RegisterAsync()
```

---

# 23.4 User Repository

```text
GetByEmailAsync()

ExistsEmailAsync()

UpdatePasswordAsync()
```

---

# 24. Unit Of Work

Todas las operaciones transaccionales utilizarán Unit Of Work.

```csharp
IUnitOfWork
```

Responsabilidades

```text
BeginTransaction()

CommitAsync()

RollbackAsync()

SaveChangesAsync()
```

---

Ejemplo

Crear evento

↓

Guardar evento

↓

Guardar auditoría

↓

Commit

Si falla

↓

Rollback

---

# 25. Specification Pattern

Para consultas complejas.

Ejemplos

Buscar eventos

↓

Categoría

↓

Ciudad

↓

Fecha

↓

Estado

↓

Texto

Todo mediante Specifications.

Evitar múltiples métodos en los repositorios.

---

# 26. AutoMapper

Toda conversión entre entidades y DTOs utilizará AutoMapper.

Ejemplos

```text
Event

↓

EventSummaryDto
```

```text
Registration

↓

RegistrationDto
```

```text
User

↓

UserProfileDto
```

Nunca realizar conversiones manuales repetitivas.

---

# 27. Validaciones

Todas las validaciones utilizarán FluentValidation.

Ejemplo

CreateEventValidator

↓

Título requerido

↓

Capacidad mayor a cero

↓

Fecha válida

---

CreateRegistrationValidator

↓

Email válido

↓

Usuario obligatorio

↓

Evento obligatorio

↓

No duplicado


# 28. Infrastructure Layer

## 28.1 Objetivo

La capa Infrastructure será responsable de implementar todos los servicios externos requeridos por la aplicación.

Entre ellos:

- Entity Framework Core
- SQL Server
- Repositories
- Unit of Work
- JWT
- Refresh Tokens
- Logging
- Auditoría
- Servicios externos
- Configuración

Esta capa implementará las interfaces definidas en Application y Domain.

---

# 28.2 Organización del Proyecto

```text
EventManagement.Infrastructure/

Persistence/

Configurations/

Repositories/

UnitOfWork/

Identity/

Authentication/

Services/

Logging/

Audit/

DependencyInjection/
```

---

# 29. Entity Framework Core

Se utilizará Entity Framework Core 8.

El DbContext será el único punto de acceso a la base de datos.

```text
ApplicationDbContext
```

Responsabilidades:

- Mapear entidades.
- Configurar relaciones.
- Configurar índices.
- Configurar restricciones.
- Ejecutar migraciones.

Nunca contendrá lógica de negocio.

---

# 29.1 Fluent API

Toda configuración de entidades se realizará mediante clases independientes.

Ejemplo:

```text
Configurations/

UserConfiguration

EventConfiguration

RegistrationConfiguration

CategoryConfiguration

RefreshTokenConfiguration
```

No se utilizarán DataAnnotations para configurar el modelo.

---

# 29.2 Convenciones

Cada configuración deberá definir:

- Nombre de la tabla.
- Clave primaria.
- Longitud de columnas.
- Restricciones.
- Relaciones.
- Índices.
- Valores por defecto.

---

# 30. Implementación de Repository Pattern

Todos los repositorios heredarán del Generic Repository.

```text
Repository<TEntity>

↓

EventRepository

RegistrationRepository

UserRepository

CategoryRepository
```

Los repositorios específicos únicamente contendrán consultas propias de su entidad.

---

# 30.1 Generic Repository

Responsabilidades:

- Obtener por Id.
- Obtener todos.
- Agregar.
- Actualizar.
- Eliminar (Soft Delete).
- Verificar existencia.

No contendrá consultas de negocio.

---

# 30.2 EventRepository

Responsabilidades:

- Obtener eventos publicados.
- Buscar eventos.
- Obtener detalle.
- Obtener estadísticas.
- Consultar disponibilidad.
- Actualizar cupos disponibles.

---

# 30.3 RegistrationRepository

Responsabilidades:

- Registrar usuario.
- Obtener registros por usuario.
- Obtener registros por evento.
- Verificar inscripción duplicada.
- Contar participantes.

---

# 31. Implementación de Unit Of Work

La implementación de Unit Of Work será responsable de coordinar todas las operaciones transaccionales.

Ejemplo:

```text
Crear Evento

↓

Guardar Evento

↓

Guardar Auditoría

↓

Guardar Categoría (si aplica)

↓

Commit
```

Si cualquier operación falla:

```text
Rollback
```

---

# 32. SQL Server

Características requeridas:

- SQL Server 2022
- Migraciones con Entity Framework
- Relaciones mediante claves foráneas
- Índices optimizados
- Soft Delete
- Concurrencia optimista (RowVersion)

No se utilizarán procedimientos almacenados en esta versión, salvo que exista un requerimiento de rendimiento claramente justificado.

---

# 33. Autenticación

El sistema utilizará JWT + Refresh Token.

---

# 33.1 Login

```text
Usuario

↓

POST /auth/login

↓

Validar credenciales

↓

Generar JWT

↓

Generar Refresh Token

↓

Guardar Refresh Token

↓

Retornar LoginResponseDto
```

---

# 33.2 Refresh Token

El Refresh Token deberá:

- Ser aleatorio y criptográficamente seguro.
- Almacenarse en base de datos.
- Tener fecha de expiración.
- Poder revocarse.
- Estar asociado a un usuario.

Cada renovación generará un nuevo Refresh Token (Token Rotation).

---

# 33.3 JWT

El JWT contendrá únicamente la información necesaria.

Claims recomendados:

```text
sub

email

name

role

jti

exp
```

No incluir información sensible.

---

# 34. Autorización

La autorización será basada en Roles.

Se utilizará:

```csharp
[Authorize(Roles = "Administrator")]
```

Y cuando aplique, Policies para reglas más específicas.

Ejemplo:

```text
CanManageEvents

CanViewStatistics

CanManageUsers
```

---

# 35. Middlewares

La API implementará los siguientes Middlewares:

1. Exception Middleware.
2. Correlation Id Middleware.
3. Request Logging Middleware.
4. Authentication Middleware.
5. Authorization Middleware.

El orden de ejecución deberá respetar las recomendaciones de ASP.NET Core.

---

# 35.1 Global Exception Middleware

Responsabilidades:

- Capturar excepciones no controladas.
- Registrar el error.
- Ocultar detalles internos.
- Retornar una respuesta estándar.

Formato de respuesta:

```json
{
  "success": false,
  "message": "Unexpected error.",
  "errors": [],
  "traceId": "..."
}
```

---

# 35.2 Correlation Id Middleware

Cada solicitud deberá tener un identificador único.

Si el cliente no envía un CorrelationId, la API generará uno automáticamente.

Este identificador deberá incluirse en todos los logs.

---

# 36. Logging

Se utilizará Serilog.

Configuraciones mínimas:

- Console.
- Archivo.
- SQL Server (opcional).
- Application Insights (preparado).

Registrar:

- Inicio de solicitudes.
- Finalización.
- Errores.
- Advertencias.
- Eventos de negocio relevantes.

Nunca registrar:

- Contraseñas.
- JWT.
- Refresh Tokens.
- Datos sensibles.

---

# 37. Swagger / OpenAPI

La API deberá documentarse completamente mediante Swagger.

Cada endpoint deberá incluir:

- Resumen.
- Descripción.
- Parámetros.
- Ejemplos.
- Códigos de respuesta.
- Requisitos de autenticación.

---

# 38. API Versioning

La API utilizará versionado por URL.

Ejemplo:

```text
/api/v1/events

/api/v1/auth

/api/v1/registrations
```

Esto permitirá evolucionar la API sin afectar clientes existentes.

---

# 39. Health Checks

Se implementarán Health Checks para verificar:

- Conectividad con SQL Server.
- Estado de la API.

Endpoints sugeridos:

```text
/health

/health/live

/health/ready
```

---

# 40. Configuración

Toda configuración se realizará mediante archivos de configuración y variables de entorno.

Ejemplos:

```text
ConnectionStrings

Jwt

Logging

Serilog

AllowedHosts

Cors

Swagger
```

No se permitirá almacenar secretos directamente en el código fuente.

---

# 41. Seguridad

## OWASP Top 10

La API deberá implementar medidas para mitigar:

- Broken Access Control.
- Cryptographic Failures.
- Injection.
- Insecure Design.
- Security Misconfiguration.
- Vulnerable Components.
- Authentication Failures.
- Software Integrity Failures.
- Logging Failures.
- SSRF.

---

# 42. CORS

La API únicamente permitirá solicitudes desde dominios autorizados.

Ejemplo:

```text
https://localhost:3000

https://app.company.com
```

No utilizar:

```text
AllowAnyOrigin()
```

en ambientes productivos.

---

# 43. Rate Limiting

Se implementará limitación de solicitudes para proteger la API.

Ejemplos:

- Login.
- Refresh Token.
- Registro de usuarios.
- Consultas públicas.

Esto ayudará a prevenir ataques de fuerza bruta y abuso del servicio.

---

# 44. Auditoría

Todas las operaciones críticas deberán generar registros de auditoría.

Ejemplos:

- Login.
- Logout.
- Creación de eventos.
- Edición de eventos.
- Eliminación de eventos.
- Registro a eventos.
- Cancelación de registros.

Cada registro deberá incluir:

- Usuario.
- Fecha.
- Acción.
- Entidad afectada.
- Valores anteriores (cuando aplique).
- Valores nuevos (cuando aplique).

---

# 45. Dependencias (Dependency Injection)

Todos los servicios, repositorios y componentes de infraestructura deberán registrarse mediante Inyección de Dependencias.

No se permitirá instanciar dependencias manualmente utilizando `new` fuera de la configuración del contenedor.

La configuración deberá centralizarse en un método de extensión para mantener la composición de la aplicación organizada.
# 46. API REST Specification

## 46.1 Objetivo

La API seguirá los principios RESTful.

Características:

- Stateless
- JSON
- Versionada
- Segura
- Documentada mediante Swagger
- Respuestas estandarizadas mediante OperationResult
- Uso consistente de códigos HTTP

---

# Base URL

```text
/api/v1
```

---

# Formato General de Respuesta

Todas las respuestas utilizarán el siguiente contrato.

```json
{
    "success": true,
    "message": "Operation completed successfully.",
    "statusCode": 200,
    "data": {},
    "errors": [],
    "traceId": "8d9d0f0d..."
}
```

---

# Formato de Error

```json
{
    "success": false,
    "message": "Validation failed.",
    "statusCode": 400,
    "data": null,
    "errors": [
        "Title is required.",
        "Capacity must be greater than zero."
    ],
    "traceId": "..."
}
```

---

# 47. Auth Controller

Ruta

```text
/api/v1/auth
```

---

## POST Login

```http
POST /auth/login
```

Request

```json
{
    "email":"admin@events.com",
    "password":"Password123*"
}
```

Response

```json
{
    "success":true,
    "data":{
        "accessToken":"",
        "refreshToken":"",
        "expiresIn":900,
        "user":{
            "id":"",
            "name":"",
            "email":"",
            "role":"Administrator"
        }
    }
}
```

Validaciones

- Email requerido.
- Password requerido.
- Usuario activo.
- Credenciales válidas.

---

## POST Refresh Token

```http
POST /auth/refresh
```

Obtiene un nuevo JWT.

---

## POST Logout

```http
POST /auth/logout
```

Invalida el Refresh Token.

---

## GET Current User

```http
GET /auth/me
```

Obtiene el usuario autenticado.

---

# 48. Event Controller

Ruta

```text
/api/v1/events
```

---

## GET Events

```http
GET /events
```

Filtros

```text
Page

PageSize

Search

CategoryId

Status

StartDate

EndDate

SortBy

SortDirection
```

Retorna

```text
PagedResult<EventSummaryDto>
```

---

## GET Event By Id

```http
GET /events/{id}
```

Retorna

```text
EventDetailDto
```

Errores

404

Evento no encontrado.

---

## POST Create Event

Administrador

```http
POST /events
```

Request

```json
{
    "title":"Clean Architecture",
    "description":"Workshop",
    "location":"Bogotá",
    "capacity":150,
    "categoryId":"..."
}
```

---

## PUT Update Event

```http
PUT /events/{id}
```

Administrador.

---

## DELETE Event

```http
DELETE /events/{id}
```

Soft Delete.

---

## PATCH Publish Event

```http
PATCH /events/{id}/publish
```

Administrador.

---

## PATCH Cancel Event

```http
PATCH /events/{id}/cancel
```

Administrador.

---

# 49. Registration Controller

Ruta

```text
/api/v1/registrations
```

---

## POST Registration

```http
POST /registrations
```

Request

```json
{
    "eventId":"...",
    "notes":"..."
}
```

Validaciones

- Usuario autenticado.
- Evento existe.
- Evento publicado.
- Cupos disponibles.
- Usuario no registrado.

---

## GET My Registrations

```http
GET /registrations/me
```

Obtiene todas las inscripciones del usuario.

---

## DELETE Registration

```http
DELETE /registrations/{id}
```

Cancela inscripción.

---

# 50. Category Controller

Ruta

```text
/api/v1/categories
```

---

GET Categories

POST Category

PUT Category

DELETE Category

Administrador.

---

# 51. User Controller

Ruta

```text
/api/v1/users
```

---

GET Profile

PUT Profile

PUT Change Password

Administrador

GET Users

DELETE User

---

# 52. Statistics Controller

Ruta

```text
/api/v1/admin/statistics
```

---

GET Dashboard

Retorna

```text
Total Events

Published Events

Completed Events

Total Registrations

Available Seats

Occupancy Percentage
```

---

GET Event Statistics

```http
GET /admin/events/{id}/statistics
```

Retorna

```text
EventStatisticsDto
```

---

GET Participants

```http
GET /admin/events/{id}/participants
```

Retorna

```text
PagedResult<ParticipantDto>
```

---

# 53. HTTP Status Codes

200 OK

201 Created

204 No Content

400 Bad Request

401 Unauthorized

403 Forbidden

404 Not Found

409 Conflict

422 Unprocessable Entity

500 Internal Server Error

Todos los endpoints deberán utilizar estos códigos de forma consistente.

---

# 54. Paginación

Todas las consultas deberán soportar paginación.

Request

```text
?page=1&pageSize=10
```

Respuesta

```json
{
    "items":[],
    "page":1,
    "pageSize":10,
    "totalRecords":100,
    "totalPages":10
}
```

---

# 55. Ordenamiento

Todas las consultas soportarán:

```text
sortBy

sortDirection
```

Ejemplo

```text
?sortBy=startDate&sortDirection=desc
```

---

# 56. Búsquedas

Se implementará búsqueda parcial.

Ejemplo

```text
?search=architecture
```

---

# 57. Filtros

Eventos

- Categoría
- Ciudad
- Estado
- Fecha
- Disponibilidad

Usuarios

- Nombre
- Email
- Rol

Registros

- Evento
- Usuario
- Estado

---

# 58. Validaciones

Todos los endpoints utilizarán FluentValidation.

Nunca DataAnnotations.

Cada Request DTO tendrá su Validator.

Ejemplo

```text
CreateEventValidator

UpdateEventValidator

LoginValidator

RegistrationValidator
```

---

# 59. AutoMapper Profiles

Cada módulo tendrá su propio Profile.

```text
AuthProfile

EventProfile

RegistrationProfile

CategoryProfile

UserProfile
```

No existirá un único Profile gigante.

---

# 60. Manejo de Excepciones

Nunca utilizar

```csharp
try
{
}
catch
{
}
```

en Controllers.

Toda excepción será capturada por el Global Exception Middleware.

Los Controllers únicamente devolverán respuestas HTTP.

---

# 61. Flujo de una Solicitud

```text
HTTP Request

↓

Controller

↓

FluentValidation

↓

Application Service

↓

Repository

↓

Unit Of Work

↓

SQL Server

↓

Repository

↓

Mapper

↓

OperationResult<T>

↓

Controller

↓

HTTP Response
```

---

# 62. Testing

## Unit Tests

Framework

```text
xUnit
```

Librerías

```text
Moq

FluentAssertions
```

Cobertura mínima

```text
80%
```

---

# Casos de prueba Auth

- Login correcto.
- Usuario inexistente.
- Contraseña incorrecta.
- Usuario inactivo.
- Refresh Token válido.
- Refresh Token inválido.
- Logout.

---

# Casos de prueba Event

- Crear evento.
- Editar evento.
- Eliminar evento.
- Publicar evento.
- Cancelar evento.
- Obtener detalle.
- Buscar eventos.
- Filtros.
- Paginación.

---

# Casos Registration

- Registro correcto.
- Evento lleno.
- Usuario duplicado.
- Evento inexistente.
- Cancelar inscripción.

---

# Casos Statistics

- Dashboard.
- Estadísticas.
- Participantes.

---

# 63. Integration Tests

Se implementarán pruebas de integración utilizando:

- ASP.NET Core TestHost
- WebApplicationFactory
- Base de datos de pruebas

Escenarios:

- Login completo.
- Registro a evento.
- Creación de evento.
- Consulta de estadísticas.
- Autorización por roles.

---

# 64. Docker

Archivos requeridos

```text
Dockerfile

docker-compose.yml

.dockerignore
```

Servicios

- API
- SQL Server

---

# 65. CI/CD

Cada Pull Request ejecutará:

1. Restore
2. Build
3. Unit Tests
4. Integration Tests
5. Code Analysis
6. Publicación del artefacto

---

# 66. Checklist Final

## Arquitectura

- [ ] Clean Architecture
- [ ] SOLID
- [ ] Repository Pattern
- [ ] Generic Repository
- [ ] Unit Of Work
- [ ] Specification Pattern
- [ ] DTO Pattern
- [ ] OperationResult
- [ ] Dependency Injection

---

## Seguridad

- [ ] JWT
- [ ] Refresh Token Rotation
- [ ] Roles
- [ ] Policies
- [ ] OWASP Top 10
- [ ] Rate Limiting
- [ ] CORS
- [ ] Headers de Seguridad

---

## Calidad

- [ ] FluentValidation
- [ ] AutoMapper
- [ ] Serilog
- [ ] Swagger
- [ ] API Versioning
- [ ] Health Checks
- [ ] Auditoría
- [ ] Soft Delete
- [ ] Optimistic Concurrency

---

## Testing

- [ ] xUnit
- [ ] Moq
- [ ] FluentAssertions
- [ ] Unit Tests
- [ ] Integration Tests
- [ ] Cobertura ≥ 80%

---

# 67. Roadmap

La arquitectura deberá permitir incorporar nuevas funcionalidades sin modificar la estructura base.

Evoluciones previstas:

- Notificaciones por correo electrónico.
- Integración con proveedores OAuth (Google/Microsoft).
- Confirmación de asistencia mediante código QR.
- Exportación de participantes a Excel y PDF.
- Dashboard con métricas avanzadas.
- Notificaciones en tiempo real mediante SignalR.
- Sistema de lista de espera cuando un evento alcance su capacidad.
- Integración con servicios de pago para eventos de pago.
- Arquitectura preparada para evolucionar a microservicios si el crecimiento del negocio lo requiere.

---

# 68. Conclusiones

Este documento define la arquitectura, las reglas de negocio, los contratos de la API y las prácticas de desarrollo para el Backend del **Event Management System**.

El proyecto deberá implementarse siguiendo estrictamente:

- Clean Architecture.
- Principios SOLID.
- Repository Pattern.
- Unit of Work.
- Operation Result Pattern.
- DTO Pattern.
- FluentValidation.
- AutoMapper.
- Entity Framework Core.
- SQL Server.
- JWT + Refresh Token.
- Seguridad basada en Roles y Policies.
- Pruebas unitarias e integración.
- Observabilidad y auditoría.

El cumplimiento de esta especificación garantizará un backend escalable, mantenible, seguro y preparado para futuras extensiones, además de asegurar una integración consistente con el Frontend desarrollado en Next.js.

