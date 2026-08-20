# 🗄️ Esquema de Base de Datos: Módulo Identity (Identidad y Acceso)

## 📌 1. Visión General
Este módulo es el pilar de la arquitectura Multi-Tenant de Mycroft. Gestiona el registro de las organizaciones (clientes), la configuración global de sus integraciones externas (Azure DevOps) y la identidad corporativa de sus empleados. 

**Diseño de Aislamiento:** La tabla `Organizations` actúa como el Tenant raíz. Todas las demás tablas del sistema (excepto configuraciones globales) deben apuntar directa o indirectamente a un `OrganizationId`.

---

## 🏗️ 2. Diccionario de Datos

### 2.1. Tabla: `Organizations`
Almacena la información del cliente B2B y sus credenciales globales cifradas para integraciones.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único global (GUID/UUID). |
| **`Name`** | `NVARCHAR(100)` | Not Null | Nombre comercial de la empresa. |
| **`DomainName`** | `NVARCHAR(100)` | **Unique**, Not Null | Dominio autorizado para auto-registro (ej. `acme.com`). |
| **`AzureDevOpsUrl`** | `NVARCHAR(255)` | Nullable | URL base de la organización en ADO (ej. `https://dev.azure.com/acme`). |
| **`AzureDevOpsPat`** | `NVARCHAR(512)` | Nullable | Personal Access Token (PAT) **cifrado en reposo**. |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Fecha de alta de la organización en Mycroft. |

### 2.2. Tabla: `Users`
Gestiona la identidad, roles y preferencias de los colaboradores dentro de una organización.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único global (GUID/UUID). |
| **`Email`** | `NVARCHAR(150)` | **Unique**, Not Null | Correo corporativo (Login ID). |
| **`PasswordHash`** | `NVARCHAR(255)` | Not Null | Hash de la contraseña generado con BCrypt. |
| **`FullName`** | `NVARCHAR(150)` | Not Null | Nombre completo para el directorio (RF 12). |
| **`Role`** | `TINYINT` | Not Null, Default `1` | Smart Enum/Int: `1` (Employee), `2` (Manager), `3` (Admin). |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Clave foránea hacia `Organizations.Id`. |
| **`EmailNotificationsActive`** | `BIT` | Not Null, Default `1` | Preferencia de notificaciones asíncronas (RF 17). |
| **`IsDeleted`** | `BIT` | Not Null, Default `0` | Flag de borrado lógico (Soft Delete). |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Fecha de registro del usuario. |

---

## ⚙️ 3. Índices y Rendimiento

Para asegurar consultas ultrarrápidas (< 300ms) durante el proceso de login y búsquedas en el directorio, se deben crear los siguientes índices en SQL Server:

* **`IDX_Users_Email`**: Índice `UNIQUE` sobre la columna `Users.Email` para acelerar la validación durante el Login.
* **`IDX_Users_Organization`**: Índice sobre `Users.OrganizationId` para optimizar el **Global Query Filter** de Entity Framework (Listado de directorio de empresa).
* **`IDX_Organizations_Domain`**: Índice `UNIQUE` sobre `Organizations.DomainName` para el proceso de validación rápida de *Fail-Fast* en el registro.

---

## 🛡️ 4. Reglas de Negocio (Domain Constraints)

1.  **Unicidad Estricta del Email:** Un mismo correo electrónico no puede existir en múltiples organizaciones. El modelo actual asume una relación `1:1` entre un Empleado y una Organización.
2.  **Protección de Credenciales:** El campo `AzureDevOpsPat` nunca debe exponerse en las consultas de Dapper (`SELECT *`); solo debe ser recuperado explícitamente por el módulo de `Integrations` y descifrado en memoria.
3.  **Inmutabilidad del Tenant:** Una vez un `User` es creado y asignado a un `OrganizationId`, este valor es inmutable. Un usuario no puede transferirse de una empresa a otra.