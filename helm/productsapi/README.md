
# Chart `productsapi`

Este Chart permite desplegar ProductsAPI en Kubernetes utilizando Helm.

Despliega los siguientes recursos:

- ConfigMap: contiene las variables de configuración de ASP.NET Core.
- Deployment: administra las réplicas de la API.
- Service: permite acceder a la API dentro del clúster.
- Secret: opcionalmente puede crearse mediante Helm.

Por seguridad, de forma predeterminada espera que el Secret `productsapi-secret` ya exista en el namespace.

## 1. Crear el namespace

```powershell
kubectl create namespace productsapi --dry-run=client -o yaml | kubectl apply -f -
```

## 2. Crear el Secret

Antes de desplegar la API, debemos crear el Secret con la cadena de conexión a PostgreSQL.

```powershell
kubectl create secret generic productsapi-secret `
  --namespace productsapi `
  --from-literal="ConnectionStrings__BootcampDb=Host=host.minikube.internal;Port=5433;Database=bootcamp_db;Username=danilo;Password=<password>" `
  --dry-run=client -o yaml | kubectl apply -f -
```

Reemplazar `<password>` por la contraseña correspondiente. No almacenar credenciales reales en este README ni en `values.yaml`.

## 3. Desplegar ProductsAPI con Helm

El siguiente comando instala el Chart o actualiza la instalación si ya existe:

```powershell
helm upgrade --install productsapi .\helm\productsapi `
  --namespace productsapi `
  --create-namespace `
  --rollback-on-failure `
  --timeout 5m `
  --set-string image.tag=1.0
```

La imagen utilizada es:

`pedrodanilomartinezsilva/productsapi:1.0`

## 4. Verificar el despliegue

Consultar el estado del release:

```powershell
helm status productsapi --namespace productsapi
```

Consultar los Pods y el Service:

```powershell
kubectl get pods,service --namespace productsapi
```

Verificar el estado del Deployment:

```powershell
kubectl rollout status deployment/productsapi --namespace productsapi
```

## 5. Acceder a la API

El Service utiliza el tipo `ClusterIP`, por lo que podemos acceder temporalmente desde nuestra PC mediante port-forward:

```powershell
kubectl port-forward --namespace productsapi service/productsapi 9090:80
```

Con el port-forward activo, acceder a:

http://localhost:9090/scalar
