
# ============================================================
# ETAPA 1: BUILD
# Restaura dependencias, compila y publica la API.
# ============================================================

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copiamos primero los archivos de configuración global.
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

# Copiamos los archivos de proyecto (.csproj).
COPY ["src/ProductsAPI.Domain/ProductsAPI.Domain.csproj", "src/ProductsAPI.Domain/"]
COPY ["src/ProductsAPI.Application/ProductsAPI.Application.csproj", "src/ProductsAPI.Application/"]
COPY ["src/ProductsAPI.Infrastructure/ProductsAPI.Infrastructure.csproj", "src/ProductsAPI.Infrastructure/"]
COPY ["src/ProductsAPI/ProductsAPI.Api.csproj", "src/ProductsAPI/"]

# Restauramos los paquetes NuGet.
RUN dotnet restore "src/ProductsAPI/ProductsAPI.Api.csproj"

# Copiamos el resto del código fuente.
COPY . .

# Publicamos la API en modo Release.
RUN dotnet publish "src/ProductsAPI/ProductsAPI.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false


# ============================================================
# ETAPA 2: FINAL
# Construye la imagen final utilizando únicamente el runtime.
# ============================================================

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Puerto interno donde escuchará nuestra API.
ENV ASPNETCORE_HTTP_PORTS=9090

EXPOSE 9090

# Copiamos los archivos publicados desde la etapa BUILD.
COPY --from=build /app/publish .

# Ejecutamos la aplicación con un usuario sin privilegios.
USER $APP_UID

ENTRYPOINT ["dotnet", "ProductsAPI.Api.dll"]
