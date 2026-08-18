# ==========================================
# Etapa 1: Compilación del Frontend (React/Node)
# ==========================================
FROM node:20-alpine AS build-node
WORKDIR /app/client

# Aprovechar la caché de capas de Docker
COPY mycroft.client/package*.json ./
RUN npm ci

# Copiar el código fuente y compilar la versión de producción
COPY mycroft.client/ ./
RUN npm run build

# ==========================================
# Etapa 2: Compilación del Backend (.NET 10)
# ==========================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-dotnet
WORKDIR /src

# Restaurar paquetes NuGet de forma aislada
COPY ["Mycroft.Server/Mycroft.Server.csproj", "Mycroft.Server/"]
RUN dotnet restore "Mycroft.Server/Mycroft.Server.csproj"

# Copiar el resto del código fuente del backend y compilar
COPY Mycroft.Server/ Mycroft.Server/
WORKDIR "/src/Mycroft.Server"
RUN dotnet publish "Mycroft.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ==========================================
# Etapa 3: Imagen Final de Producción (Runtime)
# ==========================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Exponer el puerto estándar utilizado por .NET en contenedores
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

# 1. Copiar los binarios de la API compilados
COPY --from=build-dotnet /app/publish .

# 2. Copiar los archivos estáticos de React al directorio wwwroot del servidor .NET
COPY --from=build-node /app/client/dist ./wwwroot

# Punto de entrada de la aplicación
ENTRYPOINT ["dotnet", "Mycroft.Server.dll"]