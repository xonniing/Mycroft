# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud y aclaraciones del PO del 2026-11-06; RF12; RNF02; RNF03
- **Fecha**: 2026-11-06
- **Estado**: Validada por el PO (2026-11-06)

---

## HU-02.4 — Consulta y edición del nombre propio

### Descripción

> Como usuario autenticado, quiero consultar y corregir mi nombre en mi perfil, para mantener actualizada mi identidad dentro del workspace.

### Precondiciones

- [ ] El usuario tiene sesión autenticada.
- [ ] La cuenta tiene un nombre asociado.

### Flujo Principal

1. El usuario abre Perfil desde el icono de usuario o navega a `/profile`.
2. La interfaz obtiene los datos propios desde el servidor.
3. El usuario edita su nombre completo y guarda el cambio.
4. El servidor valida y persiste el nuevo valor; la interfaz confirma el resultado.

### Flujos Alternativos

**FA-1: Cancelar edición**
1. El usuario descarta los cambios antes de guardar.
2. Se conserva el nombre previamente guardado.

### Flujos de Error

**FE-1: Nombre inválido**
1. El usuario intenta guardar un nombre vacío o mayor de 150 caracteres.
2. El sistema rechaza el cambio y señala el campo.

**FE-2: Fallo de lectura o persistencia**
1. La API no puede leer o guardar el perfil.
2. Se informa el error, se conserva el valor persistido y se permite reintentar.

### Criterios de Aceptación

- [ ] CA-1: `/profile` requiere autenticación y solo permite leer/editar el perfil del usuario de la sesión; el puerto/repositorio recibe y aplica explícitamente `OrganizationId` derivado de la misma sesión, sin depender de un global query filter aún no implementado.
- [ ] CA-2: El único campo editable en EP02 es el nombre completo.
- [ ] CA-3: El nombre es obligatorio y no supera 150 caracteres.
- [ ] CA-4: El identificador de usuario procede de la sesión autenticada; el cliente no puede cambiar el perfil de otra persona.
- [ ] CA-5: El nombre y el email se obtienen del servidor, no del JWT, porque el token actual solo incluye identificadores y claims de rol/tipo. La lectura del perfil usa Dapper contra la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection` que las escrituras EF Core; ambas tecnologías administran sus conexiones normalmente, sin compartir una instancia física `SqlConnection`. En el MVP no se usa réplica de lectura, como excepción específica a la topología objetivo de RNF02. Se conserva el objetivo de TTFB menor de 300 ms según las condiciones generales de RNF02.
- [ ] CA-6: El sistema confirma los cambios guardados y comunica fallos recuperables.
- [ ] CA-7: `GET /api/v1/profile` requiere sesión autenticada y responde `200 OK` con `FullName` y `Email` obtenidos del servidor.
- [ ] CA-8: `PATCH /api/v1/profile` requiere sesión autenticada, recibe únicamente `{ "fullName": "..." }` y responde `200 OK` con el perfil actualizado.
- [ ] CA-9: `PATCH /api/v1/profile` responde `400 Bad Request` si `fullName` está vacío, es inválido o excede 150 caracteres.
- [ ] CA-10: Las solicitudes a ambos endpoints sin sesión responden `401 Unauthorized`.
- [ ] CA-11: Ninguno de los endpoints admite `userId` en la ruta o el body; la identidad del usuario y `OrganizationId` se obtienen de la sesión.

### Mockups / Referencias Visuales

> No se proporcionan mockups. Usar la dirección visual existente de Mycroft.

### Dependencias

- **Depende de**: HU-02.1 para el acceso al perfil; identidad autenticada de HU-00.5/HU-01.3, aceptada por el PO como prerrequisito de EP02 el 2026-11-06.

### Notas del PO

> El icono de usuario debe abrir un perfil funcional. Se permite editar únicamente `FullName`, obligatorio y con máximo de 150 caracteres. El nombre y el email se obtienen del servidor; el email es de solo lectura. Teléfono y fecha de nacimiento quedan fuera del alcance aprobado de EP02.
>
> Decisión del PO del 2026-11-06 para el MVP: las lecturas Dapper y escrituras EF Core usan la misma base SQL y la misma configuración `ConnectionStrings:DefaultConnection`; cada tecnología administra sus conexiones normalmente y no comparte una instancia física `SqlConnection`. No se usa réplica de lectura en el MVP, como excepción al despliegue objetivo de RNF02. Esta decisión no confirma que la cadena esté configurada o implementada.
>
> Decisión del PO del 2026-11-06: `GET /api/v1/profile` devuelve `200 OK` con `FullName` y `Email` del servidor. `PATCH /api/v1/profile` recibe solo `{ "fullName": "..." }` y devuelve `200 OK` con el perfil actualizado; responde `400 Bad Request` si el nombre está vacío, es inválido o supera 150 caracteres. Ambos endpoints responden `401 Unauthorized` sin sesión. No se admite `userId` en ruta ni body; la identidad y `OrganizationId` proceden de la sesión.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.4 | Campo editable y su límite confirmados por el PO y el diccionario de identidad. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---|
| 1 | HU-02.4 | RF12 menciona consulta de datos privados propios, pero EP02 limita la edición al nombre y no incorpora teléfono/fecha de nacimiento. | 🟡 Menor; alcance expresamente limitado por el PO |
| 2 | HU-02.4 | Sigue pendiente configurar y verificar que la lectura Dapper y las escrituras EF Core usen efectivamente `ConnectionStrings:DefaultConnection`; la decisión PO del 2026-11-06 sobre no usar réplica en el MVP no acredita que la cadena esté implementada. | 🟡 Pendiente técnico |

## Preguntas para el PO

No quedan preguntas funcionales pendientes. El alcance parcial respecto de RF12 está aprobado para EP02; no se incorporan teléfono ni fecha de nacimiento.

### Decisiones técnicas pendientes

- Configurar y verificar el uso efectivo de `ConnectionStrings:DefaultConnection` por Dapper y EF Core; el gate de réplica queda cerrado para el MVP por decisión PO del 2026-11-06, pero no el prerequisito de configuración/implementación de la cadena.