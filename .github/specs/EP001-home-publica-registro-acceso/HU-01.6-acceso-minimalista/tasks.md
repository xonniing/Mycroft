# HU-01.6 — Acceso y registro minimalistas

## Resumen
- Total de tareas: 3.
- Capas afectadas: Frontend.
- Archivos a crear: 2.
- Archivos a modificar: 8.
- Estimación total: 4-6 horas.
- Estado de la spec: aprobada para implementación por el PO el 2026-10-31.
- Alcance: rutas `/login` y `/register` y su presentación frontend. Se conserva la Home pública de `/`; no se modifican hooks, servicios, tipos ni contratos/API.
- Dependencias funcionales ya implementadas: HU-01.2 y HU-01.3. La composición de Home en rutas auth de HU-01.5 se reemplaza solo en esas rutas.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP001-HU-01.6-T01 |
| CA-2 | EP001-HU-01.6-T01 |
| CA-3 | EP001-HU-01.6-T01, EP001-HU-01.6-T02 |
| CA-4 | EP001-HU-01.6-T02 |
| CA-5 | EP001-HU-01.6-T02 |
| CA-6 | EP001-HU-01.6-T01, EP001-HU-01.6-T02 |
| CA-7 | EP001-HU-01.6-T01, EP001-HU-01.6-T02 |
| CA-8 | EP001-HU-01.6-T01, EP001-HU-01.6-T02 |
| CA-9 | EP001-HU-01.6-T01, EP001-HU-01.6-T02 |
| CA-10 | EP001-HU-01.6-T01, EP001-HU-01.6-T02 |
| CA-11 | EP001-HU-01.6-T02 |
| CA-12 | EP001-HU-01.6-T03 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Frontend

### [EP001-HU-01.6-T01] [Refactorización] Separar las rutas auth de la composición de Home

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: HU-01.2 y HU-01.3 implementadas.  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-6, CA-7, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.test.tsx`

**Descripción**:
Renderizar `AuthPage` y `RegistrationPage` directamente en `/login` y `/register`, sin envolverlas en `PublicHomePage`. Mantener la ruta raíz `/` con la Home pública completa y conservar los destinos de login definidos por HU-01.3. El resultado de registro que figuraba como línea base de esta tarea queda supersedido por HU-01.8. No eliminar ni cambiar la implementación de `PublicHomePage`; su uso en `/` permanece vigente. No tocar los componentes de formulario ni la lógica de los flujos en esta tarea.

**Criterios de aceptación**:
- [x] `/login` y `/register` renderizan su formulario sin header, hero, secciones de capacidades o seguridad ni footer de `PublicHomePage`.
- [x] `/` sigue mostrando la Home pública completa y sus enlaces de acceso/registro.
- [x] Los tests de ruta verifican el enlace entre login y registro y que una navegación a auth no elimina ni altera la Home raíz.
- [x] Se conservaron los resultados funcionales vigentes al completar la tarea visual; la ruta actual tras alta está definida por HU-01.8 y no se reabre el trabajo de presentación.
- [x] No se modifican hooks, servicios, tipos ni contratos/API; no se añade funcionalidad fuera de CA-1 a CA-3 y preservación de CA-6 a CA-10.
- [x] Los tests Vitest de `AuthPage.test.tsx`, `RegistrationPage.test.tsx` y `PublicHomePage.test.tsx` pasan.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.test.tsx`

### [EP001-HU-01.6-T02] [Refactorización] Aplicar la composición minimalista standalone a login y registro

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.6-T01.  
**Criterios de aceptación cubiertos**: CA-3, CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Crear: `mycroft.client/src/features/auth/components/AuthLayout.tsx`
- Crear: `mycroft.client/src/features/auth/components/AuthLayout.css`
- Modificar: `mycroft.client/src/App.css`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.css`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Componer ambas pantallas con un layout standalone compartido: fondo blanco, columna compacta centrada, marca M/MYCROFT existente, formulario vigente y CTA azul. Reutilizar el símbolo tipográfico `M`, el nombre Mycroft y el copy actual de cada flujo; no copiar la interfaz de Notion. Actualizar los estilos heredados en `App.css` y los ajustes de registro en `RegistrationPage.css`, manteniendo aislados estos cambios para que `/` conserve el aspecto de la Home pública. Los formularios conservan exactamente campos, ayudas, validaciones, estados de carga/error, navegación y semántica accesible.

**Criterios de aceptación**:
- [x] Login y registro usan la misma composición visual standalone y muestran el símbolo `M`, el nombre `MYCROFT`, su formulario actual y un CTA azul.
- [x] Se conserva el copy existente de login y registro; no se incorporan textos de producto, capacidades o ayudas funcionales nuevas.
- [x] Login mantiene únicamente email y contraseña; registro mantiene nombre completo con máximo 88 caracteres, email y contraseña con la política y ayudas actuales.
- [x] Línea base al completar esta tarea visual: se conservaron los estados de carga/error y destinos vigentes en ese momento. El resultado actual del registro está definido por HU-01.8 y no reabre esta tarea.
- [x] No se modifican hooks, servicios, tipos ni contratos/API. No se añade OAuth, login social/SSO, contenido legal, recuperación de contraseña ni otra funcionalidad.
- [x] Los tests existentes de `AuthPage.test.tsx`, `RegistrationPage.test.tsx` y `PublicHomePage.test.tsx`, además del conjunto `npm test --prefix mycroft.client`, pasan.
- [x] `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.
- [x] La revisión visual manual de `/login` y `/register` a 390 px y 1280 px confirma columna y campos legibles, CTA visible, enlaces utilizables, ausencia de solapamientos y de scroll horizontal; la Home de `/` sigue visualmente intacta. Registrar el resultado en la entrega de la tarea, sin incorporar un framework visual nuevo.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/App.css`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.css`
- `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`

### [EP001-HU-01.6-T03] [Refactorización] Añadir visibilidad independiente a los campos de contraseña

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.6-T02.  
**Criterios de aceptación cubiertos**: CA-12  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthLayout.css`

**Descripción**:
Mantener ocultos por defecto la contraseña de login, la contraseña de registro y su confirmación. Añadir a cada campo un botón con icono de mostrar/ocultar y estado independiente, usando los estilos del layout existente y sin incorporar dependencias de iconos ni cambiar el valor, la validación o el contrato enviado.

**Criterios de aceptación**:
- [ ] Los tres campos comienzan con `type="password"` y cada botón tiene nombre accesible que identifica la acción sobre su campo.
- [ ] Activar el botón de un campo alterna solo ese campo entre oculto y visible; los otros dos conservan su estado.
- [ ] La confirmación sigue siendo validación local y no se añade a la petición de registro.
- [ ] Las pruebas Vitest existentes de `AuthPage.test.tsx` y `RegistrationPage.test.tsx` verifican visibilidad inicial y alternancia independiente.
- [ ] `npm run test --prefix mycroft.client`, `npm run build --prefix mycroft.client` y `npm run lint --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/coding-standards.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.6-acceso-minimalista/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `mycroft.client/package.json`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/components/AuthLayout.css`

## Advertencias
- La spec fue aprobada para implementación por el PO el 2026-10-31.
- No existen `.github/context/frontend-architecture.md`, `.github/context/frontend-standards.md` ni `.github/context/dependency-injection.md`. Se aplican las convenciones disponibles en `architecture.md` y `coding-standards.md`; DI no aplica al alcance frontend. `.github/context/database.md` tampoco existe como archivo (hay documentos bajo `.github/context/database/`), y no aplica a estas tareas.
- `PublicHomePage` conserva actualmente opciones de composición para auth usadas por pruebas, mientras la ruta raíz usa el mismo componente sin esas opciones. La tarea T01 no elimina la Home ni refactoriza esa API opcional: limita el cambio al enrutamiento real y verifica que `/` permanezca intacta.
- La revisión responsive se plantea manualmente en los viewports indicados; `package.json` configura Vitest, pero no un framework de pruebas visuales/navegador.