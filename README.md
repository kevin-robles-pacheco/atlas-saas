# Atlas SaaS

Código fuente del proyecto **Atlas SaaS**: una plataforma multiempresa (multi-tenant) construida con ASP.NET Core 8, Entity Framework Core y PostgreSQL.

Este repositorio acompaña al libro *"Atlas SaaS — Cómo construir un SaaS multiempresa moderno con ASP.NET Core"* de Kevin Robles Pacheco.

## Estructura

```
Atlas.Api            → Host HTTP, middleware, controladores
Atlas.Application    → Casos de uso (comandos y consultas)
Atlas.Domain         → Entidades y reglas de negocio
Atlas.Infrastructure → EF Core, JWT, servicios externos
Atlas.Tests          → Pruebas unitarias y de integración
```

## Requisitos

- .NET 8 SDK
- PostgreSQL (o Docker)

## Inicio rápido

```bash
cd Atlas.Api
dotnet run
```

## Licencia

MIT
