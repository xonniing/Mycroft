# Informe de Coherencia — HU-00.5

## Resumen Ejecutivo
- Estado general: ⚠️ Coherente para continuar la planificación; quedan gates técnicos de seguridad que deben cerrarse antes de iniciar las tareas indicadas.
- Bloqueantes arquitectónicos encontrados: 0.
- Advertencias: 6.
- Gaps técnicos residuales: 2 (JWT y concurrencia/consumo OTP); no son preguntas funcionales para el PO.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ Los diez criterios de aceptación tienen trazabilidad explícita en las tareas EP00-HU005-T01 a T16.
- ✅ El alcance respeta las decisiones PO: cuenta provisionada externamente, OTP obligatorio de seis dígitos a `Users.Email` mediante `IEmailService`, TTL de 15 minutos, cinco intentos, uso único, reenvío tras 60 segundos invalidando el anterior, tenant de `Users.OrganizationId`, cuatro claims, enums numéricos, access token de una hora sin refresh y error 401 genérico.
- ✅ No se incluyen registro, provisioning, resolución de tenant por dominio ni recuperación de contraseña. Los errores de entrega no autentican y no emiten JWT.

### Arquitectura Backend
- ✅ Las tareas respetan Domain → Application → Infrastructure → API. Domain no referencia infraestructura; las implementaciones de repositorios e integraciones quedan en Infrastructure.
- ✅ Los contratos de repositorio y de aplicación se expresan mediante interfaces. Los Controllers dependen de Application, no de `DbContext`, repositorios ni SQL.
- ✅ La consulta puntual de usuario y el estado OTP usan EF Core; no hay lectura masiva que exija Dapper.
- ✅ Se contemplan validadores de login, verificación y reenvío OTP, ubicados en Application y registrados explícitamente.

### Entity Framework Core y Acceso a Datos
- ✅ T03 incluye configuración Fluent API, reutilización de `MycroftDbContext`, repositorio y migración/snapshot para los desafíos OTP.
- ✅ T03 y T11 indican generar y revisar la migración sin aplicarla; no se propone actualización de base de datos ni auto-migración al arranque.
- ✅ Las lecturas/escrituras se realizan mediante interfaces de repositorio; no se propone acceso directo a `DbContext` desde Controllers.

### Inyección de Dependencias
- ✅ T10 registra manualmente servicios y validadores de Application; T11 registra repositorios e integraciones de Infrastructure; T12/T15 conectan servicios web y middleware sin assembly scanning.
- ✅ No se inyectan implementaciones concretas en Application ni Controllers.

### Arquitectura Frontend y Convenciones
- ✅ T16 ubica servicio, tipos, hook y componente dentro de `features/auth/{services,types,hooks,components}`.
- ✅ Los nombres previstos respetan PascalCase para componentes y `use` + camelCase para hooks. La llamada HTTP queda en el servicio, no en el componente.
- ✅ El cliente contempla carga, error, éxito, reenvío con cuenta regresiva y almacenamiento del access token solo en memoria.

### Manejo de errores y contratos
- ✅ T06/T07/T13 mantienen genérica la respuesta de credenciales y OTP inválidos, sin enumerar cuentas; el fallo de entrega produce no-success y no JWT.
- ✅ T14/T15 derivan `UserId`, `OrganizationId`, `Role` y `AccountType` del principal validado, no del payload.
- ✅ No se requiere mapper Entity ↔ DTO explícito en las tareas descritas; no se identifica una omisión de mapper verificable.

## Advertencias ⚠️

### Consistencia de fuentes
- ⚠️ RF01 aún contradice la HU aprobada en resolución de tenant por dominio, registro personal, claims descritos en criterios antiguos y propósito del OTP. Para HU-00.5 prevalece la spec validada y las decisiones PO indicadas; conviene armonizar RF01 en una actualización documental posterior. No modificar RF01 forma parte de esta revisión.

### Frontend
- ⚠️ RF01 exige `useMutation` de TanStack Query para login, pero el paquete no está instalado en `mycroft.client/package.json` y T16 prohíbe añadir dependencias frontend. Aclarar en el backlog si se autoriza esa dependencia o si la especificación técnica de RF01 no aplica al cliente actual.

### Verificación y documentación
- ⚠️ El backlog no incluye pruebas automatizadas. `tasks.md` indica que no existe infraestructura de tests; aun así, OTP de un solo uso, límite de intentos, concurrencia, errores genéricos y validación JWT quedan cubiertos solo por criterios/build/lint. Añadir o planificar pruebas de comportamiento cuando exista el harness.
- ⚠️ Las tareas no mencionan XML comments, metadata/Swagger en el Controller ni JSDoc para funciones exportadas. Aplicar la guía cuando esos contratos públicos lo requieran.
- ⚠️ No están disponibles `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se revisaron los contextos existentes `architecture.md`, `coding-standards.md` y `database/DB_Module_Identity.md`, además del paquete y la estructura de la HU; las conclusiones sobre los documentos ausentes no se pueden verificar directamente.
- ⚠️ T08 propaga fallos de entrega, pero no especifica logging estructurado ni límites explícitos para evitar registrar OTP, credenciales, tokens o datos personales. Definirlo al implementar conforme a los estándares de seguridad y logging.

## Bloqueantes ❌
- Ninguno según los criterios de bloqueo del agente: no se detecta acceso a `DbContext` desde Controllers, falta de DI para interfaces nuevas, ausencia de migración para la entidad nueva, violación de capas ni inyección de implementaciones concretas.

## Riesgos Técnicos Residuales

### JWT — gate previo a T09/T12
- La spec deja algoritmo, issuer/audience, claves, rotación y origen/gestión de secretos a definición técnica; T09 y T12 condicionan su ejecución a que Clarifier registre esos valores. Las tareas exigen configuración segura y fail-closed, pero el informe no inventa parámetros criptográficos.
- Acción: registrar la decisión técnica y validarla contra los requisitos de seguridad antes de iniciar T09/T12. Es un gate de implementación de esas tareas, no una pregunta al PO ni un bloqueante arquitectónico del backlog completo.

### OTP — concretar atomicidad de estado/consumo antes de T03/T07
- La solución prevista sí está delimitada: desafío persistido en SQL Server, digest HMAC, caducidad, contador, marcas de consumo/invalidez y repositorio EF Core. Falta concretar el mecanismo de concurrencia que hará atómicos el consumo, incremento de intentos y reemplazo al reenviar.
- Acción: documentar en T03/T07 el mecanismo de persistencia/concurrencia elegido y verificar emisión/reenvío concurrentes, quinto intento y consumo único. No requiere una decisión funcional adicional del PO.

## Preguntas ❓
- No quedan preguntas funcionales pendientes para el PO. Los dos puntos abiertos anteriores son decisiones técnicas que deben cerrarse en el backlog/implementación antes de ejecutar sus tareas condicionadas.

---

**Acción requerida**: mantener T09/T12 condicionadas a la decisión de configuración JWT y cerrar el mecanismo atómico OTP antes de implementar T03/T07. No iniciar esas tareas con los parámetros de seguridad o las garantías de consumo sin concretar.