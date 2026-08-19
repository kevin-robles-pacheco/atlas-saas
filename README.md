# Atlas SaaS

Código fuente del proyecto **Atlas SaaS**: una plataforma multiempresa (multi-tenant) construida con ASP.NET Core 8, Entity Framework Core y PostgreSQL.

Este repositorio acompaña al libro *“Atlas SaaS — Cómo construir un SaaS multiempresa moderno con ASP.NET Core”* de Kevin Robles Pacheco.

## Qué incluye (en la V1)

Atlas está diseñado para que el aislamiento entre empresas (tenants) sea una propiedad del sistema, no una promesa “solo de interfaz”.

En esta base puedes practicar y extender:

- Resolución del tenant desde el request (cabecera `X-Tenant-Id`).
- Autenticación con JWT (token propio).
- Autorización por roles y permisos con códigos estables (ej. `sales.create`, `customers.read`).
- Persistencia con EF Core y filtros globales por `TenantId`.
- Operación básica: endpoints de health checks.
- Pruebas que verifican accesos cruzados.

## Estructura del proyecto

```text
Atlas.SaaS.sln
Atlas.Api/            → Host HTTP, middleware, endpoints
Atlas.Application/    → Casos de uso (comandos y consultas)
Atlas.Domain/         → Entidades y reglas de negocio (sin SQL)
Atlas.Infrastructure/ → EF Core, JWT, persistencia e integraciones
Atlas.Tests/          → Pruebas unitarias e integración
```

## Requisitos

- .NET 8 SDK
- PostgreSQL (idealmente con Docker para desarrollo local)

## Configuración (variables de entorno)

Ejemplo en `.env.example`:

- `ConnectionStrings__Atlas`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__Key`
- `Jwt__ExpirationMinutes`

Nota: en desarrollo puedes usar los valores de ejemplo, pero en cualquier ambiente real usa secretos rotados y claves aleatorias.

## Ejecución local (recomendada con Docker Compose)

```bash
docker compose up --build
```

Una vez levantado:

- API en `http://localhost:8080`
- PostgreSQL en `localhost:5432`

## Health checks

La API expone:

- `GET /health/live`: el proceso está encendido
- `GET /health/ready`: la base y dependencias críticas responden
- `GET /health`: alias compatible con “ready”

## Flujo multi-tenant (alto nivel)

1. **Crear o activar un tenant (plataforma)**  
   `POST /api/platform/tenants` (endpoint de plataforma; el tenant aún no existe hasta crearla).
2. **Iniciar sesión**  
   `POST /api/auth/login` para obtener un JWT.
3. **Ejecutar acciones dentro del tenant**  
   En cada request agrega:
   - el `Authorization` con el JWT
   - la cabecera `X-Tenant-Id` con el `TenantId` correspondiente

El backend aplica la pertenencia y los filtros en persistencia; no se confía en que el cliente envíe datos de forma segura “por educación”.

## Ejecutar pruebas

```bash
dotnet test
```

## Libro (PDF/guía)

El libro acompaña al proyecto con explicación técnica y decisiones de arquitectura.

- **Español:** *Atlas SaaS — Cómo construir un SaaS multiempresa moderno con ASP.NET Core*
- **English:** *Atlas SaaS — How to Build a Modern Multi-Tenant SaaS with ASP.NET Core*

Si publicas en Gumroad, Leanpub o Amazon KDP, incluye aquí el enlace de compra/descarga.

## Licencia

MIT
