# Multi-stage build para Atlas.Api
# Compilamos con el SDK y publicamos, luego corremos con la imagen runtime
# para que la imagen final sea pequena y no incluya el SDK.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiamos primero los csproj y restauramos dependencias (cache de capas Docker).
COPY Atlas.SaaS.sln ./
COPY Atlas.Domain/Atlas.Domain.csproj Atlas.Domain/
COPY Atlas.Application/Atlas.Application.csproj Atlas.Application/
COPY Atlas.Infrastructure/Atlas.Infrastructure.csproj Atlas.Infrastructure/
COPY Atlas.Api/Atlas.Api.csproj Atlas.Api/
COPY Atlas.Tests/Atlas.Tests.csproj Atlas.Tests/

RUN dotnet restore Atlas.SaaS.sln

# Copiamos el resto del codigo y publicamos solo la API.
COPY . .
RUN dotnet publish Atlas.Api/Atlas.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Usuario no-root por seguridad basica (cap. 31 y 34 del libro).
RUN groupadd --system --gid 1001 atlas \
    && useradd --system --uid 1001 --gid atlas atlas

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

USER atlas
ENTRYPOINT ["dotnet", "Atlas.Api.dll"]
