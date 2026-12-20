# ProductosApi

API REST de productos (CRUD) en .NET 10, con Clean Architecture y CQRS, desplegable en Docker y en Kubernetes (Minikube) con Helm. Los logs estan estructurados (Serilog) y se estan centralizados en Seq.

## Arquitectura

```
src/
├── ProductosApi.Domain          
├── ProductosApi.Application     
├── ProductosApi.Infrastructure  
└── ProductosApi.Api            
```

- **CQRS**: las operacions pueden ser un comando o una consulta con su handler.
- **Validación**: FluentValidation. El stock mínimo es configurable (`ProductSettings:MinimumStock`) y se valida en POST, PUT y PATCH.
- **Errores**: un manejador que es global y devuelve `ProblemDetails`: 400 validación, 404 no encontrado, 500 problema del servidor.

## Endpoints

La API está versionada por ruta (`/api/v1`).

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/v1/productos` | Lista los productos |
| GET | `/api/v1/productos/{id}` | Obtiene un producto |
| POST | `/api/v1/productos` | Crea un producto |
| PUT | `/api/v1/productos/{id}` | Actualiza un producto |
| PATCH | `/api/v1/productos/{id}` | Actualiza campos de forma parcial |
| DELETE | `/api/v1/productos/{id}` | Elimina un producto |

Documentación interactiva OpenAPI con Scalar en Development: `/scalar/v1`.

## Configuración

| Variable | En Kubernetes | Descripción |
|---|---|---|
| `ConnectionStrings__BootcampDb` | Secret | Cadena de conexión a PostgreSQL |
| `ProductSettings__MinimumStock` | ConfigMap | Stock mínimo |
| `Seq__ServerUrl` | ConfigMap | URL de Seq |
| `Serilog__MinimumLevel__Default` | ConfigMap | Nivel mínimo de log |
| `ASPNETCORE_ENVIRONMENT` | ConfigMap | El ambiente |

## Ejecución local con Docker Compose

Levanta la API, PostgreSQL y Seq con un solo comando.

1. Copiar .env.example a .env y definir POSTGRES_PASSWORD (solo letras y números).
2. Ejecutar:

   ```powershell
   docker compose up --build
   ```

3. Abrir:
   - Scalar: http://localhost:8080/scalar/v1
   - API: http://localhost:8080/api/v1/productos
   - Seq: http://localhost:5341

Para apagar: `docker compose down`

## Ejecución local sin Docker

Requiere un PostgreSQL local con la base `bootcamp_db` y el usuario `bootcamp_user`. La cadena de conexión se guarda con User Secrets, fuera del repo:

```powershell
dotnet user-secrets set "ConnectionStrings:BootcampDb" "Host=localhost;Port=5432;Database=bootcamp_db;Username=bootcamp_user;Password=UNA_CONTRASEÑA" --project src/ProductosApi.Api
dotnet run --project src/ProductosApi.Api
```

## Despliegue en Minikube con Helm

Requisitos: Docker, Minikube, kubectl, Helm y un PostgreSQL que se pueda acceder desde el cluster 

### 1. Seq (logs centralizados)

```powershell
kubectl apply -f k8s/seq/
kubectl get pods -n logging
```

La API le envía los logs a `http://seq.logging.svc.cluster.local:5341`.

### 2. Namespace y Secret

La contraseña no está en el repositorio: el Secret se crea fuera de Helm.

```powershell
kubectl create namespace bootcamp
kubectl create secret generic bootcamp-api-secret -n bootcamp --from-literal='ConnectionStrings__BootcampDb=Host=host.minikube.internal;Port=5432;Database=bootcamp_db;Username=bootcamp_user;Password=TU_CONTRASEÑA'
```

### 3. Instalar con Helm

Usa la imagen `latest`, que publica el pipeline con la última versión del código:

```powershell
helm upgrade --install bootcamp-api .\helm\bootcamp-api `
  --namespace bootcamp `
  --set-string image.tag=latest `
  --set image.pullPolicy=Always `
  --set-string configMap.minimumStock=1 `
  --set-string configMap.seqServerUrl=http://seq.logging.svc.cluster.local:5341
```

### 4. Verificar

```powershell
kubectl get pods -n bootcamp
kubectl port-forward -n bootcamp service/bootcamp-api 8082:80
```

Probar: `http://localhost:8082/api/v1/productos` y `http://localhost:8082/scalar/v1`.


## Observabilidad

Serilog con propiedades estructuradas entre ellos: Application, ProductoId, Request, duración y envío a Seq. Para abrir Seq en Minikube:

```powershell
minikube service seq-ui -n logging --url
```

| Nivel | Cuándo se usa |
|---|---|
| Information | Operación completada, producto creado, actualizado o eliminado |
| Warning | Error esperado: validación fallida o producto no encontrado |
| Error | Excepción no controlada (responde 500) |

![Warnings en Seq](docs/capturas/warning-seq.png)
![Errores en Seq](docs/capturas/error-seq.png)
![Logs de negocio en Seq](docs/capturas/not-null-seq.png)
![Señales guardadas en Seq](docs/capturas/senales-seq.png)

## CI/CD (GitHub Actions)

El workflow `.github/workflows/ci.yml` tiene cuatro etapas:

**build**: `dotnet restore` y `dotnet build` en cada push y pull request.

**docker**: en push a `main`, construye la imagen y la publica en Docker Hub.

**deploy-simulado**: corre en GitHub, ejecuta `helm lint`, renderiza los manifiestos con el tag recién publicado.

**deploy-local**: corre en un runner self-hosted es deci la PC con Minikube y ejecuta un `helm upgrade --install`  en el namespace `bootcamp`, con el tag del commit.

Requisitos de `deploy-local`: runner activo .\run.cmd , Minikube y PostgreSQL encendidos, y el secret bootcamp-api-secret ya creado en bootcamp. Si el runner está apagado, esa etapa queda en espera y deploy-simulado sigue demostrando el CD.

Los secretos requeridos en GitHub son: `DOCKERHUB_USERNAME` y `DOCKERHUB_TOKEN`.

![Pipeline](docs/capturas/pipline.png)

## Estructura del repositorio

```
.github/workflows/   Pipeline de CI/CD
helm/bootcamp-api/   Chart de Helm
docs/capturas/       Capturas de Seq y del pipeline
k8s/                 Manifiestos y seq (k8s/seq)
src/                 Código 
Dockerfile           
docker-compose.yml   API + PostgreSQL + seq
```