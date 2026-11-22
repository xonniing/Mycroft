# 🐳 RNF 04 (Non-Functional): Contenedorización y Ecosistema Docker
## Directriz visual privada EP002

**Directriz de identidad visual EP002:** las vistas privadas de EP002, actuales y futuras, incluidos los placeholders, deben seguir el diseño vigente de la Home pública (`mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`) en colores, marca/logos, estilos y fuentes. Esta directriz no modifica los flujos funcionales definidos en este requisito.

## Estado de implementación — 2026-11-22

**Parcial.** Hay un Dockerfile multi-stage que compila el cliente y lo sirve desde el host ASP.NET Core, y Compose levanta API y SQL Server con volúmenes. La web está publicada en Azure Container Apps. El despliegue actual no usa la topología objetivo de tres contenedores con Nginx descrita en los criterios originales.

## 📌 1. Visión General y Priorización (MoSCoW)

Este requisito garantiza la paridad total entre los entornos de desarrollo, testing y producción. Al empaquetar Mycroft en contenedores, aseguramos que todas las dependencias (SDK de .NET, Node.js, librerías de sistema) viajen con la aplicación, eliminando errores de configuración y facilitando la escalabilidad horizontal en la nube o servidores locales.

| Atributo | Prioridad | Justificación Negocio | Implicación Arquitectónica |
| :--- | :--- | :--- | :--- |
| **Paridad de Entornos** | **Must-Have** | Elimina el error "en mi máquina funciona". | Dockerfiles específicos por capa. |
| **Orquestación Local** | **Must-Have** | Onboarding de desarrolladores en < 5 minutos. | `docker-compose.yml` (Stack completo). |
| **Optimización (Size)** | **Must-Have** | Despliegues rápidos y menor coste de storage. | Multi-stage builds (Build vs Runtime). |
| **Persistencia de Datos** | **Must-Have** | Evita la pérdida de datos al reiniciar contenedores. | Docker Volumes para SQL Server. |

---

## 📖 2. Criterios de Aceptación (Gherkin)

### US-RNF-04.1: Definición de Imágenes (Dockerfile)
**Criterios de Aceptación:**

* **CA 1.1: Backend (.NET 10).**
  * **Dado** el código fuente del API.
  * **Cuando** se ejecuta el build de Docker.
  * **Entonces** se utiliza una imagen base ligera (ej: `aspnet:10.0-alpine`) para el runtime final, separándola de la imagen pesada del SDK necesaria solo para compilar.
* **CA 1.2: Frontend (React).**
  * **Dado** el código fuente del cliente web.
  * **Cuando** se construye la imagen.
  * **Entonces** se compila el proyecto y los archivos estáticos se sirven mediante un servidor **Nginx** optimizado incluido en la misma imagen.

### US-RNF-04.2: Ecosistema de Desarrollo (Compose)
**Criterios de Aceptación:**

* **CA 2.1: Levantamiento del Stack.**
  * **Dado** el archivo `docker-compose.yml` en la raíz del proyecto.
  * **Cuando** un desarrollador ejecuta `docker-compose up`.
  * **Entonces** el sistema levanta automáticamente tres contenedores interconectados: `mycroft-web`, `mycroft-api` y `mycroft-db`.
* **CA 2.2: Persistencia de Base de Datos.**
  * **Dado** que el contenedor de SQL Server se detiene o elimina.
  * **Cuando** se vuelve a levantar.
  * **Entonces** todos los datos, tablas y esquemas permanecen intactos gracias al uso de **Volúmenes de Docker**.

---

## 💻 3. Especificaciones Técnicas (Copilot Guidelines)

### 3.1. Estrategia Multi-Stage (Caja Blanca)
* **Backend:** El Dockerfile debe tener al menos dos etapas: `build` (usando el SDK oficial) y `publish` (copiando solo los binarios al runtime ligero).
* **Frontend:** El Dockerfile debe usar `node:alpine` para la compilación de los assets y luego copiar el contenido resultante a la carpeta `/usr/share/nginx/html` de una imagen de Nginx.
* **.dockerignore:** Es obligatorio incluir este archivo para evitar que carpetas pesadas como `node_modules`, `bin`, `obj` o `.git` se incluyan en el contexto de construcción, optimizando el tiempo de build.

### 3.2. Configuración de Docker Compose
* **Network:** Definir una red interna privada para que el API y la DB se comuniquen de forma aislada.
* **Puertos:** Exponer el puerto del Frontend (80/443) y el del API (5000/7000) según la configuración de desarrollo.
* **Environment Variables:** Utilizar un archivo `.env` externo para gestionar las credenciales de base de datos y secretos de JWT sin exponerlos en el archivo de orquestación.

### 3.3. Seguridad en Contenedores
* **Usuario No-Root:** Configurar el contenedor para que el proceso de la aplicación se ejecute con un usuario de privilegios limitados para mitigar riesgos de escalada de privilegios en el host.

### 3.4 Base de datos local para desarrollo

El servicio `sqlserver` del Compose puede levantarse de forma independiente. El contenedor proporciona SQL Server y persistencia; no aplica migraciones ni crea automáticamente el esquema de Mycroft.

Desde PowerShell, en la raíz del repositorio, inicia únicamente SQL Server:

```powershell
docker compose up -d sqlserver
docker compose ps sqlserver
```

Conéctate desde SSMS al servidor `localhost,1433` con autenticación SQL Server, usuario `sa` y el valor local de `MSSQL_SA_PASSWORD` definido en `.env`. No compartas ni commits `.env`. En SSMS, crea una base de datos llamada `mycroftdb` si todavía no existe:

```sql
CREATE DATABASE [mycroftdb];
```

Para aplicar manualmente las migraciones pendientes a esa base local, desde PowerShell:

```powershell
$securePassword = Read-Host "MSSQL_SA_PASSWORD local" -AsSecureString
$saPassword = [System.Net.NetworkCredential]::new("", $securePassword).Password
$env:CONNECTION_STRING = "Server=localhost,1433;Database=mycroftdb;User Id=sa;Password=$saPassword;TrustServerCertificate=True;Encrypt=False"
Set-Location .\Mycroft.Server
dotnet ef database update --connection "$env:CONNECTION_STRING"
Remove-Item Env:CONNECTION_STRING
Remove-Variable securePassword, saPassword
Set-Location ..
```

`dotnet ef` debe estar instalado con una versión compatible con EF Core 10. Si falta la herramienta, instálala una vez con `dotnet tool install --global dotnet-ef --version 10.0.11`. El comando de actualización es una acción explícita del desarrollador y solo debe apuntar a `localhost,1433`; no uses aquí la connection string de Azure. GitHub Actions conserva su aplicación automática de migraciones a Azure SQL. No se aplican migraciones al ejecutar `docker compose up`, al iniciar la API ni desde Copilot.

Para parar el servidor local y conservar sus datos:

```powershell
docker compose stop sqlserver
```

No uses `docker compose down -v` si quieres conservar el volumen de datos.