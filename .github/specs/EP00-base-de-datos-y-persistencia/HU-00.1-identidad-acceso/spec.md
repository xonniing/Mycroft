# Especificación Funcional

## Metadata

- **Épica**: EP00 — Base de datos y persistencia
- **Fuente**: `.github/context/database/DB_Module_Identity.md`; `.github/docs/functional-requirement/RF01_Identity_Access.md`; aclaraciones del PO del 2026-10-12
- **Fecha**: 2026-10-12
- **Estado**: Validada

---

## HU-00.1 — Persistencia de identidad y organizaciones

### Descripción

> Como equipo de desarrollo de Mycroft, queremos definir las entidades y el esquema persistente de organizaciones y usuarios para almacenar identidad y pertenencia a tenants según el diccionario de datos.

### Precondiciones

- [x] Está disponible el diccionario del módulo Identity.
- [x] El PO respondió las preguntas iniciales de cardinalidad, unicidad, borrado, tenant, PAT y fechas.
- [x] El PO validó formalmente esta versión el 2026-10-12.

### Flujo Principal

1. Definir las entidades `Organization` y `User` a partir de los campos documentados.
2. Configurar claves, restricciones, valores por defecto e índices aprobados por el diccionario y las aclaraciones del PO.
3. Generar una migración EF Core que represente el esquema aprobado.
4. Verificar que la migración aplicada crea las tablas, relaciones e índices especificados.

### Flujos Alternativos

**FA-1: Organización personal sin dominio**
1. Una organización personal puede persistirse con `DomainName = NULL` y `IsPersonal = 1`.
2. La regla documentada establece que las organizaciones corporativas deben tener dominio.

### Flujos de Error

**FE-1: Email o dominio activo duplicado**
1. Se intenta persistir un email ya usado por un usuario activo o un dominio corporativo ya asignado.
2. Los índices únicos filtrados impiden el duplicado.
3. Un email de usuario con borrado lógico puede volver a registrarse porque la unicidad de Email solo aplica a `IsDeleted = 0`.

### Criterios de Aceptación

- [ ] CA-1: `Organizations` contiene `Id UNIQUEIDENTIFIER` como PK; `Name NVARCHAR(100)` requerido; `DomainName NVARCHAR(100)` nullable; `IsPersonal BIT` requerido con default `0`; `AzureDevOpsUrl NVARCHAR(255)` nullable; `AzureDevOpsPat NVARCHAR(512)` nullable y sin uso en el MVP; y `CreatedAt DATETIME2 NOT NULL` con default SQL `SYSUTCDATETIME()`.
- [ ] CA-2: `Users` contiene `Id UNIQUEIDENTIFIER` como PK; `Email NVARCHAR(150)` requerido; `PasswordHash NVARCHAR(255)` requerido; `FullName NVARCHAR(150)` requerido; `Role TINYINT` requerido con default `1`; `AccountType TINYINT` requerido con default `1`; `OrganizationId UNIQUEIDENTIFIER` requerido y FK a `Organizations.Id`; `EmailNotificationsActive BIT` requerido con default `1`; `IsDeleted BIT` requerido con default `0`; y `CreatedAt DATETIME2 NOT NULL` con default SQL `SYSUTCDATETIME()`. Una organización puede tener varios usuarios.
- [ ] CA-3: Se crean el índice único filtrado `IDX_Users_Email` sobre `Users.Email` con filtro `IsDeleted = 0`, el índice `IDX_Users_Organization` sobre `Users.OrganizationId` y el índice único filtrado `IDX_Organizations_Domain` sobre `Organizations.DomainName` cuando el valor no es NULL.
- [ ] CA-4: `Organization` valida en Domain que `IsPersonal = true` requiere `DomainName = NULL` y que una organización corporativa (`IsPersonal = false`) requiere `DomainName` no nulo; SQL Server refuerza la misma regla con una restricción CHECK. `User` siempre requiere `OrganizationId`, que no puede cambiar tras el registro; `AccountType` tampoco puede cambiar tras el registro. `Role` persiste los valores 1 Employee, 2 Manager, 3 Admin y `AccountType` los valores 1 Corporate, 2 Personal.
- [ ] CA-5: Las FK de Identity usan `NO ACTION` para impedir hard delete accidental de filas relacionadas; los borrados funcionales son lógicos. Un usuario con `IsDeleted = 1` no ocupa la unicidad de Email y puede volver a registrarse.
- [ ] CA-6: El PAT no se utiliza ni se persiste con valor en el MVP; `AzureDevOpsPat` permanece nullable. Cifrado de PAT queda fuera del alcance de esta HU/MVP.
- [ ] CA-7: La migración no incorpora columnas, tablas, reglas de borrado ni relaciones no especificadas en las fuentes aprobadas y estas aclaraciones.

### Mockups / Referencias Visuales

> No aplica; alcance de persistencia.

### Dependencias

- Depende de: ninguna documentada.
- Bloqueada por: validación formal del PO de esta versión revisada.

### Notas del PO

> Las respuestas del PO del 2026-10-12 confirman relación Organization 1:N User, índice filtrado de dominio, validación de la regla personal/corporativa tanto en Domain como en SQL, borrado lógico, reutilización de emails borrados, FK `NO ACTION`, PAT fuera de uso en el MVP y `CreatedAt` obligatorio con default UTC. La expresión SQL elegida para el default UTC es `SYSUTCDATETIME()`.

### Esquema documentado

| Tabla | Campo | Tipo SQL Server | Restricciones documentadas |
|---|---|---|---|
| Organizations | Id | UNIQUEIDENTIFIER | PK, NOT NULL |
| Organizations | Name | NVARCHAR(100) | NOT NULL |
| Organizations | DomainName | NVARCHAR(100) | NULL permitido; único filtrado para valores no NULL |
| Organizations | IsPersonal | BIT | NOT NULL, DEFAULT 0 |
| Organizations | AzureDevOpsUrl | NVARCHAR(255) | NULL permitido |
| Organizations | AzureDevOpsPat | NVARCHAR(512) | NULL permitido; sin uso en el MVP |
| Organizations | CreatedAt | DATETIME2 | NOT NULL, DEFAULT SYSUTCDATETIME() |
| Users | Id | UNIQUEIDENTIFIER | PK, NOT NULL |
| Users | Email | NVARCHAR(150) | NOT NULL; único filtrado para `IsDeleted = 0` |
| Users | PasswordHash | NVARCHAR(255) | NOT NULL |
| Users | FullName | NVARCHAR(150) | NOT NULL |
| Users | Role | TINYINT | NOT NULL, DEFAULT 1 |
| Users | AccountType | TINYINT | NOT NULL, DEFAULT 1 |
| Users | OrganizationId | UNIQUEIDENTIFIER | FK a Organizations.Id, NOT NULL; Organization 1:N User; FK NO ACTION |
| Users | EmailNotificationsActive | BIT | NOT NULL, DEFAULT 1 |
| Users | IsDeleted | BIT | NOT NULL, DEFAULT 0 |
| Users | CreatedAt | DATETIME2 | NOT NULL, DEFAULT SYSUTCDATETIME() |

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-00.1 | Cardinalidad Organization–User: el PO confirma una organización con múltiples usuarios. | ✅ Resuelta |
| 2 | HU-00.1 | Unicidad de DomainName: el PO confirma índice único filtrado que excluye NULL. | ✅ Resuelta |
| 3 | HU-00.1 | Coherencia IsPersonal/DomainName: el PO confirma enforcement en Domain y SQL Server. | ✅ Resuelta |
| 4 | HU-00.1 | Emails de usuarios con borrado lógico: el PO permite reutilizar el email mediante índice filtrado por `IsDeleted = 0`. | ✅ Resuelta |
| 5 | HU-00.1 | Fechas y PAT: CreatedAt sigue requerido con default UTC; el PAT no se usa en el MVP. | ✅ Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-00.1 | El diccionario refiere `FullName` a RF12; el índice maestro asigna RF12 al directorio de usuarios, mientras RF01 también lo usa en el nombre del workspace personal. No altera el esquema de esta HU. | 🟡 Menor |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
| 1 | ¿Una organización corporativa puede tener múltiples usuarios? ¿Debe ser 1:N entre Organization y User? | Sí, una organización puede tener varios usuarios. | 2026-10-12 |
| 2 | ¿Se confirma el índice único filtrado para `DomainName` NULL/no NULL tal como está descrito en el diccionario? | Sí, se confirma. | 2026-10-12 |
| 3 | ¿La regla `IsPersonal`/`DomainName` debe imponerse también en SQL Server o solo en dominio? | En ambos: Domain y SQL Server. | 2026-10-12 |
| 4 | ¿Cómo deben comportarse las FK al eliminar una organización o usuario y cómo se conserva la unicidad global del email con `IsDeleted`? | Borrado lógico; email reutilizable después de `IsDeleted = 1`; FKs con `NO ACTION` para impedir hard delete. | 2026-10-12 |
| 5 | ¿Qué mecanismo y límite de confianza se requiere para cifrar `AzureDevOpsPat` en reposo? | El PAT no se usa en el MVP y permanece NULL; cifrado fuera de alcance de esta HU/MVP. | 2026-10-12 |
| 6 | ¿Dónde deben implementarse y verificarse las invariantes de CA-4? | Dominio valida las reglas; SQL añade CHECK para coherencia IsPersonal/DomainName; campos inmutables se protegen en Domain. | 2026-10-12 |
| 7 | ¿Se mantienen las capas como carpetas dentro de Mycroft.Server o se crearán proyectos separados? | Se mantienen las capas en carpetas dentro de Mycroft.Server. | 2026-10-12 |
| 8 | ¿Qué expresión SQL se usará para los defaults UTC? | CreatedAt sigue NOT NULL con default UTC; se usa `SYSUTCDATETIME()`. | 2026-10-12 |