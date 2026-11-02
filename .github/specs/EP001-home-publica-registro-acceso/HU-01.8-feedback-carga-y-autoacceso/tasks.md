# Tareas — HU-01.8 Feedback de carga y acceso tras el registro

## Resumen
- Total de tareas: 7 (las 3 tareas de sincronización documental y las 4 tareas frontend completadas).
- Estado de la spec: aprobada por el PO el 2026-11-02.
- Capas afectadas: Documentación, Frontend. Sin cambios de backend funcional identificados.
- Archivos a crear: 3.
- Archivos a modificar: 23.
- Estimación total: 7-14 horas, condicionada a completar primero las tareas documentales.
- Contratos existentes verificados: `POST /api/v1/identity/register` devuelve `204 No Content` sin JWT para alta y `409 Conflict` con `code: "email_already_registered"` para duplicado; `POST /api/v1/identity/login` devuelve el access JWT y el cliente tiene timeout finito de 15 s.
- El cliente no añade timeout/cancelación al registro ni se establece SLA de latencia. Los errores que devuelva la API, incluidos errores de persistencia, deben finalizar el indicador y permitir reintentar.
- No se requieren cambios de esquema, persistencia, repositorios ni migraciones.

## Bloqueos y decisiones previas

- **Sincronización documental**: T01-T03 actualizan las referencias contradictorias identificadas en HU-01.2, HU-01.3, HU-01.5, HU-01.6, HU-01.7, RF01 y `README.md` antes de los cambios frontend.
- **Toast**: no existe infraestructura compartida de toast. T07 transportará el mensaje mediante el estado de navegación de React Router, lo consumirá una sola vez en el dashboard y permitirá cerrarlo; no se añade una dependencia ni se persiste el mensaje.
- **Latencia**: no se fija umbral ni se añade instrumentación de rendimiento. La carga permanece hasta que la API responde; cualquier optimización posterior requiere evidencia de perfilado y una decisión separada.
- **Índice**: `.github/specs/_index.md` no existe. Se consultó el índice funcional disponible `.github/docs/Index_Mycroft.md`.
- **Contextos no disponibles**: `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md` no existen. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md` y los cuatro diccionarios presentes bajo `.github/context/database/`.

## Línea base observada

- `/register`, `/login` y `/dashboard` están conectadas en `mycroft.client/src/App.tsx`; el dashboard protegido está implementado en `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`.
- `registrationApi` ya tipa el resultado `204`/`409` y `useRegistrationFlow` conserva el duplicado sin autenticar, pero tras alta creada la página navega actualmente a `/login`.
- `identityApi.login` ya aplica timeout de 15 s; `useAuthFlow` conserva la sesión exclusivamente en `AuthSessionProvider`, aunque aún no renderiza un overlay bloqueante ni tiene guardia síncrona de petición en vuelo.
- El registro no tiene timeout y el hook actual solo mantiene `isPending` durante la petición de registro; la nueva secuencia debe conservar ese estado hasta que acabe el login automático y no añadir timeout/cancelación al registro.
- Hay suites Vitest existentes para servicios, hooks, formularios, sesión y dashboard; no se crean proyectos de test ni dependencias nuevas.
- La API backend existente satisface CA-11 y el resultado HTTP duplicado; no se propone una tarea backend.

## Trazabilidad de criterios

| Criterio | Tareas / cobertura |
|---|---|
| CA-1 | EP001-HU-01.8-T04, T05, T07 |
| CA-2 | EP001-HU-01.8-T04, T05, T06, T07 |
| CA-3 | EP001-HU-01.8-T04, T05, T06, T07 |
| CA-4 | EP001-HU-01.8-T06 |
| CA-5 | EP001-HU-01.8-T06, T07 |
| CA-6 | EP001-HU-01.8-T07 |
| CA-7 | EP001-HU-01.8-T01, T06, T07; se reutiliza el contrato 409 existente |
| CA-8 | EP001-HU-01.8-T06, T07 |
| CA-9 | EP001-HU-01.8-T05; comportamiento existente de `identityApi` y `AuthSessionProvider` |
| CA-10 | EP001-HU-01.8-T04, T06, T07 |
| CA-11 | Línea base existente en `Mycroft.Server/Controllers/RegistrationController.cs` y `Mycroft.Server/Controllers/IdentityController.cs`; no requiere cambio de backend |

## Tabla de contenidos

- [Sincronización documental](#sincronización-documental)
- [Backend](#backend)
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Sincronización documental

### [EP001-HU-01.8-T01] [Documentación] Alinear contratos y validación del registro

**Capa**: Documentación / Clarificación  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; spec aprobada por el PO  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-7, CA-8, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/tasks.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/tasks.md`

**Descripción**:  
Sincronizar las reglas de alta y autenticación con HU-01.8. Tras `204`, el cliente usa el login existente y conserva el token solo en memoria; si falla, ofrece `/login`. Mantener `204` sin JWT en el endpoint de registro, el resultado `409` por duplicado y los criterios independientes del login normal. HU-01.7 conserva la propiedad de validación/duplicados y remite el acceso tras alta a HU-01.8.

**Criterios de aceptación**:
- [x] HU-01.2 y HU-01.7 distinguen el duplicado de alta creada y remiten el flujo de sesión/navegación tras alta a HU-01.8; no contienen criterios vigentes que prohíban el login automático.
- [x] HU-01.2 conserva `204` sin body/JWT y la rama `409` mantiene `Este correo ya está registrado.` sin iniciar login.
- [x] HU-01.3 limita sus reglas de timeout/sesión a login normal y marca como supersedida la nota anterior sobre la ruta tras registro, sin alterar contrato, token ni errores de login.
- [x] Las tareas activas de HU-01.2/HU-01.7 no exigen ausencia de auto-login tras un alta creada; las tareas históricas quedan claramente subordinadas a la regla vigente.

**Contexto a leer**:
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/tasks.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/tasks.md`
- `Mycroft.Server/Controllers/RegistrationController.cs`

### [EP001-HU-01.8-T02] [Documentación] Alinear las especificaciones visuales de acceso

**Capa**: Documentación  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; spec aprobada por el PO  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/tasks.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/spec.md`
- Modificar: `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/tasks.md`

**Descripción**:  
Marcar como supersedidas por HU-01.8 las expectativas de navegación a `/login` sin sesión automática que se conservaron en las HUs visuales. Mantener los alcances de presentación y conservar la Home pública/rutas visuales; no reabrir tareas visuales completadas ni afirmar que estas implementaron el nuevo flujo.

**Criterios de aceptación**:
- [x] HU-01.5 y HU-01.6 no contradicen el resultado de alta de HU-01.8; sus criterios de login normal y sus alcances visuales permanecen intactos.
- [x] Las tareas ya completadas quedan anotadas como línea base visual; sus afirmaciones antiguas sobre destino de registro no se presentan como comportamiento vigente ni como implementación del auto-login.
- [x] No se cambia el contrato HTTP, los formularios ni el trabajo visual ya completado.

**Contexto a leer**:
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/tasks.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/tasks.md`

### [EP001-HU-01.8-T03] [Documentación] Sincronizar RF01 y README

**Capa**: Documentación  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna; spec aprobada por el PO  
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-7, CA-8, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/docs/functional-requirement/RF01_Identity_Access.md`
- Modificar: `README.md`

**Descripción**:  
Actualizar las afirmaciones de RF01 y README sobre ausencia de auto-login tras alta. Mantener que el endpoint de registro no emite JWT, que el token procede del endpoint de login y que el duplicado permanece en `/register`; remitir a HU-01.8 para el overlay, la sesión en memoria, el fallback y el toast.

**Criterios de aceptación**:
- [x] RF01 y README describen el auto-login mediante el endpoint de login existente y no afirman que el usuario deba pasar por `/login` tras alta exitosa.
- [x] Ambos documentos conservan que el endpoint de registro no emite JWT y que el duplicado muestra el mensaje aprobado sin autenticar.
- [x] No se alteran requisitos de autenticación ajenos al flujo de alta ni se presentan funciones no implementadas como disponibles.

**Contexto a leer**:
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `.github/docs/functional-requirement/RF01_Identity_Access.md`
- `.github/docs/Index_Mycroft.md`
- `README.md`

## Backend

Sin tareas de cambio funcional: la línea base revisada en `RegistrationController` distingue alta (`204 No Content`, sin JWT) de duplicado (`409` con `code: "email_already_registered"`); `IdentityController` expone el login existente. No cambiar endpoint, esquema ni persistencia por esta HU. No se fija un SLA ni se añade timeout de cliente al registro.

## Frontend

### [EP001-HU-01.8-T04] [Creación] Añadir overlay bloqueante compartido a las pantallas de acceso

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.8-T01, T02 y T03  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/shared/components/BlockingLoadingOverlay.tsx`
- Crear: `mycroft.client/src/shared/components/BlockingLoadingOverlay.css`
- Crear: `mycroft.client/src/shared/components/BlockingLoadingOverlay.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthLayout.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthLayout.css`

**Descripción**:  
Crear el overlay de pantalla completa reutilizable para registro y login e integrarlo en `AuthLayout` mediante estado ocupado y mensaje accesible. Mientras está visible, bloquear interacción por puntero y teclado con el contenido subyacente; no sustituir las guardias de petición en vuelo de cada hook. No introducir una librería visual ni cambiar la composición de las páginas.

**Criterios de aceptación**:
- [x] El overlay ocupa la pantalla y expone el estado de carga de forma accesible, con mensaje acorde a la operación.
- [x] Cuando está activo, el contenido de `AuthLayout` no admite interacción por puntero ni teclado; cuando termina, se restaura la interacción.
- [x] Las pruebas Vitest existentes/nuevas de `BlockingLoadingOverlay.test.tsx` verifican renderizado, accesibilidad y transición visible/oculto.
- [x] No se añade dependencia; `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `mycroft.client/src/features/auth/components/AuthLayout.tsx`
- `mycroft.client/src/features/auth/components/AuthLayout.css`

### [EP001-HU-01.8-T05] [Refactorización] Bloquear el login normal durante su petición

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.8-T04  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- Modificar: `mycroft.client/src/features/auth/hooks/useAuthFlow.test.ts`

**Descripción**:  
Conectar `useAuthFlow.isPending` al overlay compartido con un mensaje de login y añadir una guardia síncrona para que dobles envíos antes del siguiente render no creen más de una petición. Reutilizar `identityApi.login` y su timeout actual de 15 s. En éxito conservar sesión en memoria y navegación normal a `/dashboard`; en error/timeout limpiar el estado, mantener formulario y mensaje genérico, sin sesión ni navegación.

**Criterios de aceptación**:
- [x] El overlay bloqueante aparece durante login y desaparece al resolver con éxito, error o timeout.
- [x] Una petición login en curso no puede dispararse de nuevo por doble submit; al completar un fallo recuperable se permite reintentar.
- [x] Éxito conserva el access token solo en `AuthSessionProvider` y el flujo normal navega al dashboard.
- [x] Rechazo o timeout conserva el formulario y error genérico, sin sesión ni navegación.
- [x] Las pruebas Vitest cubren doble envío, overlay, éxito, error y recuperación; `identityApi` conserva su timeout de 15 s.
- [x] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`
- `mycroft.client/src/features/auth/services/identityApi.ts`

### [EP001-HU-01.8-T06] [Refactorización] Encadenar registro y login automático con una sola carga

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.8-T04  
**Criterios de aceptación cubiertos**: CA-2, CA-3, CA-4, CA-5, CA-7, CA-8, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- Modificar: `mycroft.client/src/features/auth/hooks/useRegistrationFlow.test.ts`

**Descripción**:  
Extender el flujo existente para que solo el resultado `created` invoque `identityApi.login` con el email y contraseña ya enviados al registro. Mantener `isPending` activo sin interrupción entre ambas peticiones y añadir guardia síncrona contra doble envío. Reutilizar el timeout finito existente de login, pero no añadir timeout ni cancelación a la petición de registro. Si el registro sigue pendiente, mantener `isPending`; al recibir respuesta de error de la API, terminar la carga y permitir reintentar. El resultado `emailAlreadyRegistered` conserva el mensaje actual y nunca llama a login. Si se creó la cuenta pero falló el login automático, devolver un estado diferenciado que no reintente el registro ni cree sesión.

**Criterios de aceptación**:
- [x] Solo `204/created` provoca exactamente una llamada al login existente con las credenciales introducidas; no se navega a `/login` antes del intento.
- [x] `isPending` permanece activo sin interrupción durante registro y login automático, y se limpia al recibirse una respuesta exitosa o errónea; no hay timeout ni cancelación cliente para registro y se conserva el timeout finito de login.
- [x] El duplicado `409` no llama al login, no crea sesión y sigue mostrando `Este correo ya está registrado.`.
- [x] Un fallo/validación del registro no llama al login y permite corregir y reintentar.
- [x] Un fallo/timeout de login tras el alta devuelve estado de cuenta creada pero sin sesión y no vuelve a llamar al registro; deja el fallback `/login` a la UI.
- [x] La sesión se establece solo con el token devuelto por `identityApi.login` mediante `AuthSessionProvider`; no se usa storage persistente, cookie ni refresh token.
- [x] Las pruebas Vitest cubren orden de llamadas, estado de carga continuo, promesa de registro aún pendiente, respuesta de error del registro, duplicado, fallo/timeout de login, doble envío y estado de sesión.
- [x] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.7-validacion-y-auto-login/spec.md`
- `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`
- `mycroft.client/src/features/auth/services/registrationApi.ts`
- `mycroft.client/src/features/auth/services/identityApi.ts`
- `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`

### [EP001-HU-01.8-T07] [Refactorización] Navegar al dashboard y mostrar el toast de alta

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.8-T04 y T06  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5, CA-6, CA-7, CA-8, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`
- Modificar: `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.test.tsx`

**Descripción**:  
Conectar los resultados del hook con la navegación. Tras login automático correcto, navegar a `/dashboard` pasando `Registro completado` en el estado de navegación de React Router; el dashboard protegido consume el mensaje una sola vez y muestra un toast accesible con acción de cierre. No persistir el mensaje ni añadir una infraestructura genérica de notificaciones. Si la cuenta se creó pero falló el login, informar claramente de ambas cosas, ofrecer un enlace a `/login` y bloquear un nuevo envío de registro desde ese estado. Conservar la ruta `/register` para duplicados y errores recuperables del registro.

**Criterios de aceptación**:
- [x] Registro y login automático correctos dejan sesión en memoria y navegan a `/dashboard`; el dashboard muestra `Registro completado` después de la navegación.
- [x] El toast se transporta por estado de navegación, se consume una sola vez, puede cerrarse de forma accesible y no depende de persistir tokens ni del estado local de la página de registro.
- [x] El duplicado conserva `/register`, muestra literalmente `Este correo ya está registrado.` y no crea sesión.
- [x] Si la cuenta se creó pero falla login automático, la interfaz informa que la cuenta existe y no pudo iniciarse sesión, ofrece `/login` y no permite reenviar el registro completado.
- [x] Error de registro mantiene formulario y permite reintento; el estado de cuenta creada no se presenta como login completado.
- [x] Las pruebas Vitest cubren navegación, toast exacto y consumo único en dashboard, overlay visible durante registro/login automático, registro todavía pendiente y overlay persistente hasta resolver la petición, duplicado, error de registro, fallo de login automático, ausencia de sesión inválida y bloqueo de reenvío.
- [x] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.8-feedback-carga-y-autoacceso/spec.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/components/SessionDashboardPlaceholder.tsx`
- `mycroft.client/src/shared/auth/AuthSessionProvider.tsx`

## Advertencias

- La spec de HU-01.8 fue aprobada por el PO el 2026-11-02.
- La secuencia de dependencias es acíclica: T01/T02/T03 → T04 → T05 y T06 → T07. T05 y T06 pueden avanzar en paralelo tras T04.
- La línea base revisada ya cumple el contrato backend de alta `204` sin JWT y duplicado `409`; si la futura revisión de código encuentra una desviación, resolverla en el backlog propietario del endpoint (HU-01.2), no crear una modificación backend duplicada aquí.
- No se fija objetivo de rendimiento ni se añade timeout al registro. No se ejecutaron builds ni tests durante esta descomposición.