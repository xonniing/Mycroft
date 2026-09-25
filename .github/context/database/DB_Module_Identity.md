# 🗄️ Esquema de Base de Datos: Módulo Identity (Identidad y Acceso)

## 📌 1. Visión General
Este módulo es el pilar de la arquitectura Multi-Tenant de Mycroft. Gestiona el registro de las organizaciones (clientes), la configuración global de sus integraciones externas (Azure DevOps) y la identidad corporativa de sus empleados. 

**Diseño de Aislamiento:** La tabla `Organizations` actúa como el Tenant raíz. Todas las demás tablas del sistema (excepto configuraciones globales) deben apuntar directa o indirectamente a un `OrganizationId`.

---

## 🏗️ 2. Diccionario de Datos

### 2.1. Tabla: `Organizations`
Almacena la información del cliente B2B y sus credenciales globales cifradas para integraciones. También actúa como tenant personal auto-creado para usuarios con dominio público.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único global (GUID/UUID). |
| **`Name`** | `NVARCHAR(100)` | Not Null | Nombre comercial de la empresa o workspace personal. |
| **`DomainName`** | `NVARCHAR(100)` | **Unique**, **Nullable** | Dominio corporativo autorizado (ej. `acme.com`). `NULL` para cuentas personales. |
| **`IsPersonal`** | `BIT` | Not Null, Default `0` | `1` si es un tenant personal auto-creado (dominio público). `0` si es corporativo. |
| **`AzureDevOpsUrl`** | `NVARCHAR(255)` | Nullable | URL base de la organización en ADO. Solo aplicable a cuentas corporativas. |
| **`AzureDevOpsPat`** | `NVARCHAR(512)` | Nullable | Personal Access Token (PAT) **cifrado en reposo**. Solo aplicable a cuentas corporativas. |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Fecha de alta de la organización en Mycroft. |

### 2.2. Tabla: `Users`
Gestiona la identidad, roles y preferencias de los colaboradores dentro de una organización.

| Columna | Tipo de Dato (SQL Server) | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| **`Id`** | `UNIQUEIDENTIFIER` | **PK**, Not Null | Identificador único global (GUID/UUID). |
| **`Email`** | `NVARCHAR(150)` | **Unique**, Not Null | Correo electrónico (Login ID). Corporativo o personal. |
| **`PasswordHash`** | `NVARCHAR(255)` | Not Null | Hash de la contraseña generado con BCrypt (coste 12). |
| **`FullName`** | `NVARCHAR(150)` | Not Null | Nombre completo para el directorio (RF 12). |
| **`Role`** | `TINYINT` | Not Null, Default `1` | Smart Enum: `1` (Employee), `2` (Manager), `3` (Admin). |
| **`AccountType`** | `TINYINT` | Not Null, Default `1` | Smart Enum: `1` (Corporate), `2` (Personal). |
| **`OrganizationId`** | `UNIQUEIDENTIFIER` | **FK**, Not Null | Clave foránea hacia `Organizations.Id`. Siempre presente (personal o corporativo). |
| **`EmailNotificationsActive`** | `BIT` | Not Null, Default `1` | Preferencia de notificaciones asíncronas (RF 17). |
| **`IsDeleted`** | `BIT` | Not Null, Default `0` | Flag de borrado lógico (Soft Delete). |
| **`CreatedAt`** | `DATETIME2` | Not Null, Default UTC | Fecha de registro del usuario. |

---

## ⚙️ 3. Índices y Rendimiento

Para asegurar consultas ultrarrápidas (< 300ms) durante el proceso de login y búsquedas en el directorio, se deben crear los siguientes índices en SQL Server:

* **`IDX_Users_Email`**: Índice `UNIQUE` sobre `Users.Email` para acelerar la validación durante el Login.
* **`IDX_Users_Organization`**: Índice sobre `Users.OrganizationId` para optimizar el **Global Query Filter** de Entity Framework (listado de directorio de empresa).
* **`IDX_Organizations_Domain`**: Índice `UNIQUE FILTERED` sobre `Organizations.DomainName WHERE DomainName IS NOT NULL` — permite la unicidad solo en dominios corporativos, ignorando los `NULL` de cuentas personales.

---

## 🛡️ 4. Reglas de Negocio (Domain Constraints)

1. **Unicidad Estricta del Email:** Un mismo correo electrónico no puede existir en múltiples organizaciones. Relación `1:1` entre un usuario y una organización.
2. **Todo usuario pertenece a un Tenant:** `OrganizationId` es siempre **Not Null**. Los usuarios personales tienen su propio tenant auto-creado (`IsPersonal = true`).
3. **Dominio Nullable solo en cuentas personales:** `Organizations.DomainName` es `NULL` exclusivamente cuando `IsPersonal = true`. Las organizaciones corporativas siempre tienen dominio.
4. **AccountType es inmutable tras el registro:** No se puede cambiar de `Personal` a `Corporate` ni viceversa una vez creado el usuario.
5. **Protección de Credenciales:** El campo `AzureDevOpsPat` nunca debe exponerse en consultas Dapper (`SELECT *`); solo lo recupera explícitamente el módulo `Integrations`.
6. **Inmutabilidad del Tenant:** Una vez un `User` es asignado a un `OrganizationId`, este valor es inmutable.