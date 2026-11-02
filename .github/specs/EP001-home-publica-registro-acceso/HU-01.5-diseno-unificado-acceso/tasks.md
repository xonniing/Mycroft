# Tareas — HU-01.5 Diseño unificado de acceso y registro

## Resumen
- Total de tareas: 3.
- Capas afectadas: Frontend.
- Archivos a crear: 0.
- Archivos a modificar: 10 archivos existentes únicos.
- Estimación total: 3-6 horas (0.375-0.75 días laborables).
- Estado de la spec: aprobada para implementación por el PO el 2026-10-31.
- Alcance: presentación frontend. No se modifican servicios API, contratos, hooks de flujo ni backend: el código y las pruebas actuales permiten preservar los comportamientos existentes sin esos cambios.
- Composición propuesta: `PublicHomePage` recibe el contenido del hero y el modo de navegación como props opcionales; las rutas login/registro reutilizan su header, hero, secciones y footer, y componen el formulario existente en la columna derecha. En `/` se conserva el visual y navegación actuales. La estrategia define únicamente el punto de composición, sin introducir visuales o contenido nuevos fuera de la Home de HU-01.1.

## Trazabilidad de criterios

| Criterio | Tareas |
|---|---|
| CA-1 | EP001-HU-01.5-T01, EP001-HU-01.5-T02, EP001-HU-01.5-T03 |
| CA-2 | EP001-HU-01.5-T01, EP001-HU-01.5-T02, EP001-HU-01.5-T03 |
| CA-3 | EP001-HU-01.5-T01, EP001-HU-01.5-T02 |
| CA-4 | EP001-HU-01.5-T01, EP001-HU-01.5-T03 |
| CA-5 | EP001-HU-01.5-T01, EP001-HU-01.5-T02, EP001-HU-01.5-T03 |
| CA-6 | EP001-HU-01.5-T01, EP001-HU-01.5-T02, EP001-HU-01.5-T03 |
| CA-7 | EP001-HU-01.5-T02 |
| CA-8 | EP001-HU-01.5-T03 |
| CA-9 | EP001-HU-01.5-T02, EP001-HU-01.5-T03 |
| CA-10 | EP001-HU-01.5-T03 |
| CA-11 | EP001-HU-01.5-T02 |

## Tabla de contenidos
- [Frontend](#frontend)
- [Advertencias](#advertencias)

## Frontend

### [EP001-HU-01.5-T01] [Refactorización] Habilitar la composición de Home y formulario en el hero

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- Modificar: `mycroft.client/src/features/publicHome/components/PublicHomePage.test.tsx`

**Descripción**:
Extender la Home existente con una composición opcional para el contenido del hero y un modo que determine la única ruta opuesta ofrecida por el header y el CTA del hero. Sin contenido de formulario, `/` conserva sus acciones y visual actual de Proyectos/Tareas/Tiempo. Con contenido de formulario, el slot sustituye ese visual en la columna derecha; header, copy/CTA del hero, capacidades, seguridad y footer conservan la estructura, identidad y contenido español de HU-01.1. Permitir copy UX únicamente dentro del material ya aprobado, sin atribuir capacidades no entregadas. Mantener el comportamiento responsive con las media queries existentes como referencia, sin fijar una nueva dirección visual.

**Criterios de aceptación**:
- [x] La Home sin props de composición mantiene su contenido, rutas y visual de `/` actuales.
- [x] El slot de composición se muestra en la columna derecha del hero en vez del visual workflow, sin ocultar ni sustituir header, capacidades, seguridad o footer.
- [x] Los modos login/registro permiten que header y CTA del hero expongan solo la ruta opuesta; el modo no añade un CTA a la ruta actual.
- [x] El contenido se mantiene en español y no añade visuales ni afirmaciones de producto fuera de los definidos en la Home existente y la spec.
- [x] La estructura permite consultar Home y formulario tanto en móvil como en escritorio; una comprobación visual en 390 px y 1280 px confirma que no hay desbordamiento horizontal ni contenido inaccesible.
- [x] Vitest en `PublicHomePage.test.tsx` verifica la Home sin composición, las secciones retenidas y los destinos/opciones de navegación de ambos modos.
- [x] `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `npm test --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- `.github/docs/Index_Mycroft.md`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.tsx`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.css`
- `mycroft.client/src/features/publicHome/components/PublicHomePage.test.tsx`

### [EP001-HU-01.5-T02] [Refactorización] Integrar el formulario de login en la Home pública

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.5-T01  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-5, CA-6, CA-7, CA-9, CA-11  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/App.css`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/AuthPage.test.tsx`

**Descripción**:
Componer `/login` con `PublicHomePage` y colocar en el slot del hero el formulario existente de `AuthPage`, retirando únicamente su shell visual independiente. Mantener `useAuthFlow`, los campos email/contraseña, los estados de carga y error y la navegación exitosa a `/dashboard`; no cambiar servicios, requests, sesión ni contrato. En esta ruta el header y CTA del hero enlazan a `/register`, sin presentarse como CTA de login. Ajustar los estilos existentes para que el formulario se integre en el hero y siga siendo usable en móvil y escritorio. Mantener la redirección vigente a `/dashboard` si el usuario autenticado abre `/login`.

**Criterios de aceptación**:
- [x] `/login` presenta la Home completa de HU-01.1 y el formulario de login en la columna derecha del hero, en lugar del workflow visual.
- [x] El formulario solicita únicamente email y contraseña y conserva labels, validaciones, comportamiento, estado de carga y mensaje de error actuales.
- [x] Un login exitoso conserva la sesión vigente y navega a `/dashboard`; un rechazo/fallo permanece en `/login` y conserva el error actual.
- [x] En header y CTA del hero el destino es `/register`; ninguno ofrece `/login` como acción de navegación en esa ruta.
- [x] La ruta sigue redirigiendo una sesión autenticada a `/dashboard`; no se altera el comportamiento de `/` ni `/register`.
- [x] La Home y el formulario son accesibles en móvil y escritorio; una comprobación visual en 390 px y 1280 px confirma lectura del formulario y secciones sin desbordamiento horizontal.
- [x] Vitest en `AuthPage.test.tsx` y `PublicHomePage.test.tsx` cubre acceso a la ruta, campos, error, carga, sesión/navegación a dashboard y navegación opuesta.
- [x] `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `npm test --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.3-login-mfa/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- `.github/docs/Index_Mycroft.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/App.css`
- `mycroft.client/src/features/auth/components/AuthPage.tsx`
- `mycroft.client/src/features/auth/components/AuthPage.test.tsx`
- `mycroft.client/src/features/auth/hooks/useAuthFlow.ts`

### [EP001-HU-01.5-T03] [Refactorización] Integrar el formulario de registro en la Home pública

**Capa**: Frontend  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.5-T01, EP001-HU-01.5-T02  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-4, CA-5, CA-6, CA-8, CA-9, CA-10  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `mycroft.client/src/App.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.css`
- Modificar: `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`

**Descripción**:
Componer `/register` con `PublicHomePage` y colocar en el slot del hero el formulario existente de `RegistrationPage`, retirando únicamente su shell visual independiente. Mantener los campos actuales, `maxLength` del nombre, patrón y política de contraseña, y estados de carga/error. El destino posterior al alta se define actualmente en HU-01.8, fuera del alcance visual de esta tarea. No modificar API, contrato ni validaciones. En esta ruta header y CTA del hero enlazan a `/login`; los estilos adaptan el formulario a la composición y a los viewports móvil y escritorio sin crear una estética ajena a la Home.

**Criterios de aceptación**:
- [x] `/register` presenta la Home completa de HU-01.1 y el formulario de registro en la columna derecha del hero, en lugar del workflow visual.
- [x] Se conservan exactamente nombre completo con máximo de 88 caracteres, email y contraseña con la validación/política actual, así como labels y ayudas existentes.
- [x] Línea base al completar esta tarea: se conservaron estados de carga/error y el destino entonces vigente. El resultado actual del registro está definido por HU-01.8 y no forma parte del alcance visual de esta tarea completada.
- [x] En header y CTA del hero el destino es `/login`; ninguno ofrece `/register` como acción de navegación en esa ruta.
- [x] La Home y el formulario son accesibles en móvil y escritorio; una comprobación visual en 390 px y 1280 px confirma lectura del formulario y secciones sin desbordamiento horizontal.
- [x] Vitest en `RegistrationPage.test.tsx` y `PublicHomePage.test.tsx` cubre campos y validaciones, error, carga, navegación tras registro, ausencia de sesión y navegación opuesta.
- [x] `npm run build --prefix mycroft.client`, `npm run lint --prefix mycroft.client` y `npm test --prefix mycroft.client` terminan sin errores.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.2-registro/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.1-home-publica/spec.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.5-diseno-unificado-acceso/spec.md`
- `.github/docs/Index_Mycroft.md`
- `mycroft.client/src/App.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.tsx`
- `mycroft.client/src/features/auth/components/RegistrationPage.css`
- `mycroft.client/src/features/auth/components/RegistrationPage.test.tsx`
- `mycroft.client/src/features/auth/hooks/useRegistrationFlow.ts`

## Advertencias

- La spec HU-01.5 fue aprobada para implementación por el PO el 2026-10-31.
- No existe `.github/specs/_index.md`. Para localizar y contextualizar los requisitos funcionales se consultó `.github/docs/Index_Mycroft.md` y las specs fuente HU-01.1, HU-01.2 y HU-01.3.
- No existen `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`; se aplican las convenciones feature-based de `.github/context/coding-standards.md`, la arquitectura de `.github/context/architecture.md` y las instrucciones globales del repositorio. Los contextos de DI y base de datos no aplican a este alcance frontend.
- Las pruebas Vitest existentes son las de `PublicHomePage`, `AuthPage` y `RegistrationPage`; no se propone añadir un framework de navegador. La respuesta responsive se verifica con los estilos y una comprobación visual documentada en viewport móvil y escritorio.
