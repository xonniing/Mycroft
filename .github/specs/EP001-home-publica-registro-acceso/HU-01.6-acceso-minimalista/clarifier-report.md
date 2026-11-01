# Informe de Coherencia — HU-01.6

## Revisión Clarifier — 2026-10-31

### Resumen Ejecutivo
- Estado general: ⚠️ **Coherente y lista para ejecutar T03**; los controles CA-12 aún no están implementados en el código inspeccionado.
- Bloqueantes: **0**.
- Advertencias: **1**.
- Se revisaron íntegramente `spec.md`, `tasks.md`, las instrucciones del agente y el contexto/documentación disponible. Revisión estática solamente; no se ejecutaron tests, build ni lint.

### Validaciones ✅

#### Spec ↔ Tasks
- ✅ CA-1 a CA-11 tienen trazabilidad a T01/T02; CA-12 está asignado explícitamente a T03.
- ✅ T03 nombra los tres campos requeridos —contraseña de login, contraseña de registro y confirmación—, exige ocultos por defecto y alternancia independiente por botón.
- ✅ T03 asigna pruebas a `AuthPage.test.tsx` y `RegistrationPage.test.tsx` para estado inicial y alternancia independiente; también exige conservar confirmación local y no alterar el request.
- ✅ T01/T02 limitan el cambio a las rutas de autenticación y su composición visual. La Home pública raíz y los resultados de login/registro quedan fuera de cambios funcionales.

#### Código, rutas y pruebas
- ✅ `mycroft.client/src/App.tsx` registra `/login` y `/register` con `AuthPage` y `RegistrationPage`; `/` mantiene `PublicHomePage`. Los enlaces entre flujos existen.
- ✅ `AuthPage.tsx` y `RegistrationPage.tsx` usan actualmente `type="password"` por defecto. La confirmación se compara localmente y `RegistrationPage` envía solo nombre, email y contraseña.
- ✅ El código aún no contiene botones de mostrar/ocultar ni estado independiente. `RegistrationPage.test.tsx` comprueba que los dos campos de registro empiezan ocultos; `AuthPage.test.tsx` todavía no comprueba el tipo inicial del campo de login ni hay pruebas de toggles. T03 cubre expresamente estas brechas.
- ✅ Las rutas y carpetas usadas por las tareas corresponden a componentes feature-based reales. `mycroft.client/package.json` declara `test` (Vitest), `build` y `lint`, y las dos suites solicitadas existen. No se ejecutaron.
- ✅ La autenticación conserva el error genérico y los destinos existentes según la implementación y pruebas actuales; T03 no cambia servicios, hooks ni API.
- ✅ Se marcaron T01 y T02 completadas en `tasks.md`; el código revisado es consistente con separación standalone de `/login` y `/register`. T03 permanece pendiente.

#### Arquitectura backend
- ✅ El alcance es solo frontend; no requiere cambios de backend, repositorios, DI, EF Core, migraciones ni validadores.

### Advertencias ⚠️

1. **Contextos requeridos no disponibles.** Faltan `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` y `.github/context/frontend-standards.md`. Se consultaron `.github/context/architecture.md`, `.github/context/coding-standards.md`, los módulos existentes bajo `.github/context/database/`, las specs dependientes y el código frontend real. Los contextos de base de datos/DI no son aplicables a estas tareas, pero se deja constancia de su ausencia.

### Bloqueantes ❌
- Ninguno. CA-12 está concretado en una tarea pendiente y en archivos de prueba existentes; el código no conforme constituye trabajo pendiente de T03, no una omisión del plan.

### Preguntas ❓
- Ninguna. La decisión del PO sobre iconos, independencia y estado inicial oculto está expresada en CA-12.

**Acción requerida:** ejecutar T03 y verificar sus pruebas Vitest de forma independiente por campo. No se modificaron código, spec ni tasks durante esta revisión.

## Informe anterior supersedido — conservar solo como historial

## Resumen Ejecutivo
- Estado general: ✅ Lista para implementación: la aprobación integral explícita del PO está registrada en la spec el 2026-10-31.
- Bloqueantes técnicos/funcionales identificados: 0.
- Gate de aprobación del PO pendiente: 0; requisito satisfecho.
- Advertencias: 3.

La revisión es documental y de lectura estática de los archivos de la HU y del código cliente relevante. No se implementó ningún cambio funcional ni se ejecutaron pruebas; las pruebas y comprobaciones de build/lint que figuran en `tasks.md` son criterios pendientes para la implementación.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ La matriz de trazabilidad asigna los once criterios CA-1 a CA-11: T01 cubre la separación de rutas y la preservación funcional; T02 completa la composición visual, responsive y exclusiones de alcance.
- ✅ La secuencia de implementación es coherente: T01 depende de HU-01.2 y HU-01.3 implementadas y separa las rutas; T02 depende de T01 y aplica el layout compartido. La aprobación integral requerida ya está satisfecha.
- ✅ No se identifican tareas ajenas al alcance descrito. El cambio está limitado a presentación y rutas frontend; excluye hooks, servicios, tipos y contrato/API.

### Arquitectura y alcance
- ✅ Los componentes que se modifican o crean permanecen en `mycroft.client/src/features/auth/components/`, y el enrutamiento se limita a `mycroft.client/src/App.tsx`, en línea con la organización por feature observada.
- ✅ La HU no introduce servicios, hooks, tipos, persistencia ni cambios backend; las verificaciones de capas backend, repositorios, DI, EF Core y validadores no aplican a estas tareas.
- ✅ No se propone una dependencia frontend nueva ni una llamada API desde componentes nuevos. Los formularios existentes conservan sus hooks de flujo.

### Rutas y preservación de flujos
- ✅ En el código actual, `/` presenta `PublicHomePage` a visitantes anónimos; la Home contiene header, hero, capacidades, seguridad, footer y enlaces a login/registro. T01 especifica conservar esa ruta y la Home completa. También debe preservarse la redirección vigente a `/dashboard` cuando la sesión está activa.
- ✅ Actualmente `/login` y `/register` envuelven sus formularios en `PublicHomePage`; T01 identifica explícitamente esa composición como el cambio requerido, sin eliminar `PublicHomePage` ni cambiar su uso en `/`.
- ✅ `AuthPage` conserva email y contraseña, errores/carga del flujo y navegación a `/dashboard` tras login exitoso. `AuthSessionProvider` guarda el token en estado React en memoria, no en almacenamiento persistente. La redirección de sesión activa desde `/login` también está en el enrutamiento actual y debe permanecer.
- ✅ `RegistrationPage` conserva nombre completo con máximo 88 caracteres, email, política de contraseña, carga/errores y navegación a `/login` tras éxito; el hook de registro no crea una sesión.
- ✅ Los componentes actuales ofrecen enlaces de ida y vuelta entre login y registro. T01/T02 requieren preservarlos y no introducir OAuth, proveedores sociales, recuperación de contraseña, contenido legal ni otras funciones fuera de CA-11.
- ✅ Las tareas requieren pruebas Vitest de autenticación, registro y Home, build y lint; T02 además exige revisión visual manual en 390 px y 1280 px y registrar el resultado. Esto es un plan de validación, no evidencia de ejecución.

## Advertencias ⚠️

### Documentación e índices
- ⚠️ `.github/specs/_index.md` no existe. Se consultó `.github/docs/Index_Mycroft.md`; ese documento indexa requisitos funcionales/no funcionales y estado del proyecto, no la estructura del backlog. La HU y sus tareas identifican explícitamente sus dependencias y alcance.
- ⚠️ No están disponibles `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Su ausencia no constituye un bloqueo adicional para esta revisión: se contrastó la organización observable con `architecture.md`, `coding-standards.md` y el código existente. Los documentos backend especializados ausentes (`.github/context/database.md` y `.github/context/dependency-injection.md`) no aplican al alcance exclusivamente frontend; sí existe la carpeta `.github/context/database/`.

### Riesgo visual / comprobación
- ⚠️ `App.css` contiene reglas globales para `body` y `#root`, además de estilos de autenticación. Al crear el layout standalone, T02 debe aislar sus reglas visuales para no alterar la Home; la tarea ya exige conservar `/` y revisar visualmente la Home en los viewports indicados. `package.json` configura Vitest, pero no se identificó un framework de pruebas visuales/navegador.

## Bloqueantes Técnicos/Funcionales ❌
- Ninguno identificado en la especificación, las tareas y el código cliente revisado.

## Aprobación del PO ✅
- La aprobación integral explícita de la spec está registrada en `spec.md` con fecha 2026-10-31. El gate de aprobación está satisfecho y no quedan bloqueos para iniciar la implementación.

## Preguntas ❓
- No quedan preguntas pendientes para esta revisión; la aprobación integral del PO quedó confirmada el 2026-10-31.

---

**Acción requerida**: iniciar la implementación conforme a `tasks.md`, preservando la Home pública de `/` y los flujos existentes. Este informe no implica que la implementación se haya realizado ni que se hayan ejecutado pruebas funcionales.