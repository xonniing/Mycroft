# 🛡️ RF 01 (Feature): Gestión de Acceso y Autenticación

## 📌 1. Visión General y Priorización (MoSCoW)

Este módulo es la puerta de entrada a **Mycroft**. Se encarga de validar la identidad del usuario, resolver a qué organización (Tenant) pertenece mediante su dominio de email, y emitir los tokens necesarios para interactuar con la API.

El sistema soporta dos tipos de acceso:
- **Corporativo**: el dominio del email coincide con un `Organizations.DomainName` registrado en BD.
- **Personal (MVP)**: el dominio es público (gmail.com, hotmail.com, etc.). Se permite el registro y se crea automáticamente una organización personal (`IsPersonal = true`) vinculada en exclusiva al usuario.

| Funcionalidad | Prioridad | Justificación Negocio |
| :--- | :--- | :--- |
| **Login y Resolución de Tenant** | **Must-Have** | Crítico para el acceso y el aislamiento de datos (Multi-Customer). |
| **Registro Personal (dominios públicos)** | **Must-Have (MVP)** | Permite pruebas y onboarding sin contrato corporativo previo. |
| **Validación de Dominio Corporativo** | **Must-Have** | Resolución de Tenant corporativo para usuarios B2B. |
| **Recuperación Contraseña OTP** | **Should-Have** | Autogestión del usuario para reducir carga de soporte. |

---

## 📖 2. Historias de Usuario y Criterios de Aceptación (Gherkin)

### US-ID-01: Autenticación y Resolución de Entorno
> **Como** usuario de Mycroft (corporativo o personal),
> **Quiero** acceder de forma segura con mi email y contraseña,
> **Para** gestionar mis proyectos y tareas de forma aislada.

**Criterios de Aceptación:**

* **CA 1.1: Resolución de tipo de cuenta (Dominio).**
  * **Dado** que un usuario intenta iniciar sesión o registrarse
  * **Cuando** introduce su correo electrónico
  * **Entonces** el sistema extrae el dominio del email y consulta `Organizations.DomainName` en BD.
  * **Y** si el dominio existe → es una cuenta **Corporativa** (flujo B2B).
  * **Y** si el dominio NO existe (ej. gmail.com, hotmail.com) → es una cuenta **Personal** (flujo MVP).

* **CA 1.2: Registro de cuenta personal (dominio público).**
  * **Dado** que un usuario introduce un email de dominio público y una contraseña
  * **Cuando** el email no existe aún en BD
  * **Entonces** el sistema crea automáticamente una `Organization` con `IsPersonal = true` y `Name = "{FullName}'s Workspace"`
  * **Y** crea el `User` con `AccountType = Personal` vinculado a esa organización.
  * **Y** devuelve un JWT con los claims `UserId`, `OrganizationId` y `Role = Employee`.

* **CA 1.3: Acceso exitoso para usuario pre-registrado.**
  * **Dado** que un usuario introduce su email y contraseña correcta
  * **Cuando** el sistema verifica que el usuario existe y está activo (`IsDeleted == false`)
  * **Entonces** se genera un token JWT
  * **Y** el usuario es redirigido al Dashboard principal.

* **CA 1.4: Denegación de acceso (Usuario no autorizado).**
  * **Dado** que un usuario introduce credenciales incorrectas o no está registrado
  * **Cuando** el sistema intenta validar la cuenta
  * **Entonces** la API devuelve un error `401 Unauthorized`
  * **Y** la interfaz muestra el mensaje genérico: *"Usuario no autorizado"* (previniendo enumeración de cuentas).

### US-ID-02: Recuperación de Acceso (OTP)
> **Como** empleado que ha olvidado su contraseña,
> **Quiero** recuperar mi acceso mediante un código de validación,
> **Para** poder entrar al sistema sin depender de un administrador.

**Criterios de Aceptación:**

* **CA 2.1: Generación y caducidad de OTP.**
  * **Dado** que un usuario solicita recuperar su contraseña
  * **Cuando** introduce su email corporativo válido
  * **Entonces** el sistema genera un token OTP numérico (6 dígitos)
  * **Y** lo almacena con una validez estricta de **15 minutos**.

---

## 💻 3. Especificaciones Técnicas de Implementación (Copilot Guidelines)

Esta sección define las directrices arquitectónicas para el código generado en C# (.NET 10) y React.

### 3.1. Frontend (React 19 / TanStack Query)
* **API Client:** La petición POST a `/api/v1/identity/login` se debe envolver en un `useMutation` de TanStack Query.
* **Manejo de UI:** * Durante el estado `isPending` de la mutación, el botón de "Iniciar Sesión" debe deshabilitarse y mostrar un spinner.
  * Los errores se deben capturar en el bloque `onError` de la mutación y mostrarse usando componentes Toast.
* **Gestión de Sesión:** El token JWT recibido debe inyectarse en el estado de `Zustand` (o Contexto) y configurarse en los **Interceptors de Axios** (`Authorization: Bearer <token>`) para futuras peticiones.

### 3.2. Backend (C# .NET 10 / API)
* **Resolución de tipo de cuenta (Application Layer):**
  * Extraer el dominio del email (`email.Split('@')[1]`).
  * Consultar `Organizations` por `DomainName` via Dapper (lectura rápida).
  * Si existe → flujo corporativo: verificar que el usuario está pre-registrado en esa organización.
  * Si no existe → flujo personal: auto-registro permitido, crear `Organization` + `User` en una sola transacción EF Core.
* **Validación (Application Layer):** Crear un `LoginCommandValidator` y `RegisterPersonalCommandValidator` usando **FluentValidation** para validar el formato del email y que la contraseña cumpla la política mínima de seguridad.
* **Lógica de Dominio:**
  * Se debe consultar a la base de datos (vía EF Core) si el email existe y si `IsDeleted == false`.
  * La contraseña debe verificarse contra el hash almacenado usando BCrypt.
* **Auto-creación de Tenant Personal:**
  * La `Organization` personal se crea con `IsPersonal = true`, `Name = "{FullName}'s Workspace"` y `DomainName = null`.
  * El `User` se crea con `AccountType = Personal` (valor `2` del enum).
* **Generación JWT (Security):**
  * El token JWT debe incluir obligatoriamente los claims: `UserId`, `OrganizationId`, `AccountType` y `Role`.
  * El tiempo de expiración (TTL) del JWT debe ser corto (1 hora), configurado en `appsettings.json`.
* **OTP Generation:** El token de 6 dígitos debe guardarse en `IMemoryCache` o la base de datos vinculado al `UserId`, con `DateTimeOffset` de 15 minutos de validez.