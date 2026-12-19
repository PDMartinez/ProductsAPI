# ProductsAPI

**API REST desarrollada con ASP.NET Core .NET 10, Clean Architecture, CQRS y PostgreSQL.**

ProductsAPI es una API REST para la gestión de productos. El proyecto aplica separación de responsabilidades mediante Clean Architecture y CQRS, incorpora validaciones, persistencia con Entity Framework Core y PostgreSQL, documentación OpenAPI con Scalar y manejo centralizado de excepciones.

También contempla la contenerización con Docker, el despliegue en Kubernetes mediante Minikube y Helm, y la observabilidad con Serilog y Seq. El proceso de integración y despliegue continuo se encuentra definido mediante GitHub Actions.

---

## Tabla de contenidos

- [Características](#características)
- [Tecnologías](#tecnologías)
- [Arquitectura](#arquitectura)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Funcionalidades y endpoints](#funcionalidades-y-endpoints)
- [Requisitos previos](#requisitos-previos)
- [Configuración y ejecución local](#configuración-y-ejecución-local)
- [Documentación interactiva](#documentación-interactiva)
- [Docker](#docker)
- [Kubernetes y Minikube](#kubernetes-y-minikube)
- [Despliegue con Helm](#despliegue-con-helm)
- [Logging y observabilidad](#logging-y-observabilidad)
- [CI/CD con GitHub Actions](#cicd-con-github-actions)
- [Seguridad](#seguridad)
- [Licencia](#licencia)

## Características

- Operaciones CRUD para la gestión de productos.
- API REST implementada con ASP.NET Core Minimal APIs.
- Clean Architecture organizada en cuatro proyectos.
- CQRS para separar operaciones de lectura y escritura.
- Commands, Queries, Handlers y Behaviors.
- Validaciones mediante FluentValidation.
- Persistencia con Entity Framework Core y PostgreSQL.
- Manejo centralizado de excepciones.
- Configuración externa del stock mínimo.
- Documentación OpenAPI y pruebas interactivas con Scalar.
- Construcción de imágenes con Docker y publicación en Docker Hub.
- Despliegue en Kubernetes mediante Minikube.
- Parametrización y administración de recursos con Helm.
- Logging estructurado con Serilog y centralización de eventos con Seq.
- Automatización CI/CD mediante GitHub Actions.

## Tecnologías

| Tecnología | Uso |
|---|---|
| C# / .NET 10 | Lenguaje y plataforma de desarrollo |
| ASP.NET Core Minimal APIs | Exposición de endpoints REST |
| Clean Architecture | Separación de responsabilidades |
| CQRS | Separación de consultas y comandos |
| FluentValidation | Validación de solicitudes |
| Entity Framework Core | Acceso y persistencia de datos |
| Npgsql | Proveedor de PostgreSQL |
| PostgreSQL | Base de datos relacional |
| OpenAPI / Scalar | Documentación y prueba de endpoints |
| Docker | Construcción y ejecución de contenedores |
| Docker Hub | Registro de imágenes |
| Kubernetes / Minikube | Orquestación local de contenedores |
| Helm | Gestión de despliegues |
| Serilog | Logging estructurado |
| Seq | Centralización y consulta de eventos |
| GitHub Actions | Automatización CI/CD |

## Arquitectura

La solución está organizada en cuatro capas:

| Proyecto | Responsabilidad |
|---|---|
| `ProductsAPI.Api` | Presentación HTTP, configuración de servicios, middleware y endpoints. |
| `ProductsAPI.Application` | Casos de uso, Commands, Queries, Handlers, Behaviors y validadores. |
| `ProductsAPI.Domain` | Entidades, reglas de negocio y contratos fundamentales. |
| `ProductsAPI.Infrastructure` | Persistencia y acceso a datos mediante EF Core y PostgreSQL. |

### Dependencias entre capas

- `ProductsAPI.Api` referencia Application e Infrastructure.
- `ProductsAPI.Application` referencia Domain.
- `ProductsAPI.Infrastructure` referencia Application y Domain.
- `ProductsAPI.Domain` permanece independiente de las demás capas.

### Flujo de una solicitud

1. `ProductsEndpoints` recibe la solicitud HTTP y envía un Command o Query.
2. `ISender` proporciona el contrato de mensajería utilizado por los endpoints.
3. `Sender` resuelve el Handler y organiza el pipeline.
4. `LoggingBehavior` registra la ejecución y los errores.
5. `ValidationBehavior` ejecuta los validadores registrados.
6. El Handler ejecuta el caso de uso.
7. Las abstracciones de datos delegan el acceso a Infrastructure.
8. Infrastructure utiliza EF Core para comunicarse con PostgreSQL.

### CQRS

**Queries (lectura)**

- `GetProductsQuery`
- `GetProductByIdQuery`

Las consultas utilizan `IProductsReadStore`.

**Commands (escritura)**

- `CreateProductCommand`
- `UpdateProductCommand`
- `PatchProductCommand`
- `DeleteProductCommand`

Las operaciones de escritura utilizan `IProductRepository` e `IUnitOfWork`.

> El proyecto utiliza un mecanismo de mensajería propio basado en `ISender` y `Sender`.

## Estructura del repositorio

La organización principal del repositorio es:

```text
ProductsAPI/
├── .github/
│   └── workflows/
│       └── ci-cd.yml
├── helm/
│   └── productsapi/
│       ├── templates/
│       ├── Chart.yaml
│       ├── README.md
│       └── values.yaml
├── k8s/
│   └── seq/
│       ├── 00-namespace.yaml
│       ├── 01-pvc.yaml
│       ├── 02-deployment.yaml
│       └── 03-service.yaml
├── src/
│   ├── ProductsAPI/
│   ├── ProductsAPI.Application/
│   ├── ProductsAPI.Domain/
│   └── ProductsAPI.Infrastructure/
├── .dockerignore
├── .gitignore
├── Dockerfile
├── Directory.Build.props
├── Directory.Packages.props
├── LICENSE
├── ProductsAPI.slnx
└── README.md
```

## Funcionalidades y endpoints

La ruta base de los recursos es:

```text
/v1/api/products
```

| Método | Ruta | Descripción | Respuestas principales |
|---|---|---|---|
| GET | `/v1/api/products` | Lista productos; admite el filtro opcional `search`. | 200 OK |
| GET | `/v1/api/products/{id}` | Obtiene un producto por identificador. | 200 OK / 404 |
| POST | `/v1/api/products` | Registra un producto. | 201 Created / 400 |
| PUT | `/v1/api/products/{id}` | Reemplaza los datos de un producto. | 200 OK / 400 / 404 |
| PATCH | `/v1/api/products/{id}` | Actualiza parcialmente un producto. | 200 OK / 400 / 404 |
| DELETE | `/v1/api/products/{id}` | Elimina un producto. | 204 No Content / 404 |

### Filtrar productos

```http
GET /v1/api/products?search=teclado
```

### Registrar un producto

`POST /v1/api/products`

```json
{
  "name": "Teclado mecánico",
  "description": "Teclado RGB",
  "price": 250000,
  "stock": 15
}
```

### Actualizar un producto

`PUT /v1/api/products/1`

```json
{
  "name": "Mouse Gamer",
  "description": "Mouse RGB",
  "price": 150000,
  "stock": 25
}
```

### Actualización parcial

`PATCH /v1/api/products/1`

```json
{
  "price": 140000,
  "stock": 20
}
```

En la implementación actual, los campos enviados como `null` conservan su valor anterior. Por tanto, el contrato actual de PATCH no distingue entre omitir `Description` y solicitar explícitamente que se establezca en `null`.

## Requisitos previos

Para desarrollar y ejecutar el proyecto se necesitan:

- .NET 10 SDK.
- PostgreSQL.
- Visual Studio o un editor compatible con .NET.
- Docker Desktop, para trabajar con contenedores.
- kubectl, Minikube y Helm, para el despliegue local en Kubernetes.

## Configuración y ejecución local

### 1. Clonar el repositorio

```bash
git clone https://github.com/PDMartinez/ProductsAPI.git
cd ProductsAPI
```

### 2. Configurar PostgreSQL

La aplicación obtiene la cadena de conexión mediante la clave `BootcampDb`. Configura el valor correspondiente a tu instalación local.

Ejemplo de estructura para `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "BootcampDb": "Host=localhost;Port=5433;Database=bootcamp_db;Username=bootcamp_user;Password=TU_PASSWORD"
  },
  "ProductSettings": {
    "MinimumStock": 10
  }
}
```

Los valores de host, puerto, base de datos, usuario y contraseña deben coincidir con tu entorno. El ejemplo no contiene credenciales reales.

**Seguridad:** no guardes contraseñas reales en archivos versionados. Para desarrollo local utiliza .NET User Secrets o variables de entorno.

### 3. Restaurar dependencias

Desde la raíz de la solución:

```bash
dotnet restore ProductsAPI.slnx
```

### 4. Compilar

```bash
dotnet build ProductsAPI.slnx
```

### 5. Ejecutar la API

```bash
dotnet run --project src/ProductsAPI/ProductsAPI.Api.csproj
```

Durante el desarrollo local, la aplicación se ha ejecutado en:

```text
http://localhost:5010
```

Si el perfil de ejecución o la configuración local utiliza otro puerto, utiliza la URL que muestre la consola al iniciar la aplicación.

## Documentación interactiva

La API utiliza OpenAPI y Scalar para documentar y probar los endpoints.

Con la aplicación ejecutándose en el entorno de desarrollo, abre:

```text
http://localhost:5010/scalar
```

Si la aplicación se inicia en otro puerto, reemplaza `5010` por el puerto correspondiente.

## Docker

El repositorio incluye un `Dockerfile` con construcción Multi-Stage, separando la compilación de la ejecución de la aplicación.

### Construir la imagen

Desde la raíz del repositorio:

```bash
docker build -t productsapi:1.2 .
```

### Ejecutar un contenedor

Ejemplo orientativo (la cadena de conexión debe adaptarse al entorno de PostgreSQL):

```bash
docker run -d \
  --name productsapi \
  -p 9090:9090 \
  -e ConnectionStrings__BootcampDb="TU_CADENA_DE_CONEXION" \
  productsapi:1.2
```

### Publicar en Docker Hub

Autenticarse:

```bash
docker login
```

Etiquetar la imagen:

```bash
docker tag productsapi:1.2 pedrodanilomartinezsilva/productsapi:1.2
```

Publicar:

```bash
docker push pedrodanilomartinezsilva/productsapi:1.2
```

Imagen utilizada en el despliegue documentado:

```text
pedrodanilomartinezsilva/productsapi:1.2
```

## Kubernetes y Minikube

ProductsAPI se desplegó en un clúster local de Kubernetes creado con Minikube y Docker como controlador.

La configuración de la aplicación contempla tres réplicas, un Service de tipo ClusterIP, configuración externa mediante ConfigMap y Secret, probes, recursos y contextos de seguridad.

### Recursos principales

| Recurso | Responsabilidad |
|---|---|
| Deployment | Mantiene las réplicas de ProductsAPI. |
| Pods | Ejecutan los contenedores de la API. |
| Service (ClusterIP) | Proporciona un punto de acceso interno estable. |
| ConfigMap | Proporciona parámetros no confidenciales. |
| Secret | Proporciona la cadena de conexión y otros datos sensibles. |
| Probes | Comprueban el inicio, disponibilidad y estado de los contenedores. |

### Iniciar Minikube

```bash
minikube start --driver=docker
```

Comprobar el clúster:

```bash
minikube status
kubectl get nodes
```

### Acceder a la API

Con el despliegue activo, ejecutar:

```bash
kubectl port-forward -n productsapi service/productsapi 9090:80
```

Mientras el comando permanezca activo, Scalar estará disponible en:

```text
http://localhost:9090/scalar
```

Para detener el túnel, presiona `Ctrl+C` en la terminal.

## Despliegue con Helm

El Helm Chart de ProductsAPI se encuentra en:

```text
helm/productsapi/
```

Los parámetros de despliegue se administran mediante `values.yaml` y las plantillas de `templates/`.

Entre los parámetros configurables se encuentran la imagen, etiqueta, réplicas, puertos, configuración de ASP.NET Core, niveles de logging, stock mínimo, dirección de Seq, recursos, probes y contextos de seguridad.

### Validar el Chart

```bash
helm lint ./helm/productsapi
```

### Inspeccionar los manifiestos renderizados

```bash
helm template productsapi ./helm/productsapi
```

### Preparar el Secret de Kubernetes

El Chart está configurado para utilizar un Secret administrado por separado (`secret.create: false`). Antes de desplegar, debe existir `productsapi-secret` en el namespace `productsapi` y contener la clave:

```text
ConnectionStrings__BootcampDb
```

No incluyas credenciales reales en `values.yaml`, en el repositorio ni en comandos que puedan quedar guardados en el historial de la terminal.

### Instalar o actualizar ProductsAPI

Crear el namespace si todavía no existe:

```bash
kubectl create namespace productsapi
```

Si ya existe, Kubernetes informará que el recurso ya está creado; puedes continuar con el despliegue.

Instalar o actualizar:

```bash
helm upgrade --install productsapi ./helm/productsapi `
  --namespace productsapi `
  --set-string image.tag=1.2
```

El carácter de continuación con acento grave corresponde a PowerShell. En Bash, puedes escribir el comando en una sola línea o utilizar `\` al final de cada línea.

### Verificar el despliegue

```bash
kubectl get pods -n productsapi
kubectl get services -n productsapi
kubectl rollout status deployment/productsapi -n productsapi
```

El despliegue documentado de la versión 1.2 alcanzó tres Pods de ProductsAPI en estado Running.

## Logging y observabilidad

ProductsAPI utiliza Serilog para generar registros estructurados y Seq para centralizar y consultar los eventos.

### Serilog

La integración registra eventos de la aplicación y solicitudes HTTP. El middleware de logging registra información como método, ruta, código de respuesta y duración de la solicitud.

También utiliza el encabezado:

```http
X-Correlation-Id
```

Este identificador permite relacionar eventos correspondientes a una misma solicitud.

Los niveles de registro HTTP se clasifican de la siguiente manera:

| Código HTTP | Nivel |
|---|---|
| 1xx–3xx | Information |
| 4xx | Warning |
| 5xx | Error |

### Seq en Kubernetes

Seq se despliega en el namespace:

```text
logging
```

La API utiliza el servicio interno de ingesta:

```text
http://seq.logging.svc.cluster.local:5341
```

Se configuraron dos servicios con propósitos diferentes:

- `seq` (ClusterIP): recibe eventos desde las aplicaciones dentro del clúster.
- `seq-ui` (NodePort): expone la interfaz web de Seq.

### Acceder a la interfaz de Seq

Ejecutar:

```bash
kubectl port-forward -n logging service/seq-ui 8080:80
```

Abrir en el navegador:

```text
http://localhost:8080
```

La terminal debe permanecer abierta mientras se utiliza el túnel.

La integración se verificó comprobando la llegada a Seq de eventos generados por ProductsAPI desde las réplicas desplegadas en Kubernetes.

## CI/CD con GitHub Actions

El workflow del repositorio se encuentra en:

```text
.github/workflows/ci-cd.yml
```

El proceso documentado contempla dos etapas:

### Continuous Integration (CI)

Se ejecuta ante cambios publicados en la rama `main` y admite ejecución manual. Incluye tareas de restauración, compilación, pruebas configuradas, validación del Helm Chart y construcción y publicación de la imagen Docker.

### Continuous Deployment (CD)

El despliegue depende de que CI finalice correctamente. Se ejecuta en un Runner self-hosted con Windows que tiene acceso al clúster Minikube.

Las tareas documentadas incluyen la verificación de Minikube, el despliegue de Seq, la instalación o actualización de ProductsAPI mediante Helm y la comprobación del estado de los recursos y de la disponibilidad HTTP de la API.

### Flujo general

```text
Developer
   |
   v
Git push (main)
   |
   v
GitHub Actions
   |
   v
Continuous Integration
   |
   +--> Restore dependencies
   |
   +--> Build / Tests
   |
   +--> Helm validation
   |
   +--> Docker build and push
             |
             v
          Docker Hub
             |
             v
Continuous Deployment
             |
             v
     Self-hosted Runner
             |
             v
          Minikube
             |
             v
       Helm deployment
             |
             v
        ProductsAPI
             |
             v
      Deployment checks
```

Los nombres de los Secrets y variables requeridos deben consultarse en el workflow y configurarse en GitHub Actions antes de ejecutar el despliegue.

## Seguridad

Se consideran las siguientes prácticas:

- No versionar cadenas de conexión, contraseñas ni tokens.
- Mantener los archivos con credenciales fuera del repositorio.
- Proporcionar los datos sensibles mediante mecanismos de configuración segura.
- Utilizar Kubernetes Secrets para inyectar información sensible en los Pods.
- Separar configuración no confidencial (ConfigMap) de información sensible (Secret).
- Aplicar restricciones de seguridad a los contenedores.
- Configurar solicitudes y límites de CPU y memoria.
- Utilizar probes para verificar el estado de los contenedores.

> Los valores de Kubernetes Secret suelen representarse en Base64, pero Base64 no es cifrado. Protege el acceso al clúster, limita los permisos y utiliza mecanismos de gestión de secretos apropiados para el entorno.

## Licencia

Este proyecto se distribuye bajo la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para conocer los términos correspondientes.
