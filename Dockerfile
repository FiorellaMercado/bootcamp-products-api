# ---------- Etapa 1: compilar ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo los archivos de proyecto: Docker cachea el restore
# y no vuelve a descargar paquetes si solo cambió el código.
COPY Directory.Build.props Directory.Packages.props ./
COPY src/ProductosApi.Domain/ProductosApi.Domain.csproj               src/ProductosApi.Domain/
COPY src/ProductosApi.Application/ProductosApi.Application.csproj     src/ProductosApi.Application/
COPY src/ProductosApi.Infrastructure/ProductosApi.Infrastructure.csproj src/ProductosApi.Infrastructure/
COPY src/ProductosApi.Api/ProductosApi.Api.csproj                     src/ProductosApi.Api/
RUN dotnet restore src/ProductosApi.Api/ProductosApi.Api.csproj

# Ahora sí el código fuente y la publicación
COPY src/ src/
RUN dotnet publish src/ProductosApi.Api/ProductosApi.Api.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- Etapa 2: imagen final (solo runtime) ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=9090
EXPOSE 9090

# Usuario NUMÉRICO (no "app"): el chart usa runAsNonRoot y Kubernetes
# solo puede verificar el usuario si es un UID.
USER $APP_UID

ENTRYPOINT ["dotnet", "ProductosApi.Api.dll"]