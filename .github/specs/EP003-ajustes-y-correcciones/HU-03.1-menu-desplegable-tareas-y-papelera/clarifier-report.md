# Informe de Coherencia — HU-03.1 Menú desplegable para Tareas y Papelera

## Resumen Ejecutivo
- Estado general: ⚠️ Coherente y sin bloqueantes; las advertencias son documentales y de precisión de pruebas, no requieren decisión del PO.
- Bloqueantes encontrados: **0**.
- Advertencias encontradas: **3**.
- Preguntas pendientes para el PO: **0**.
- La spec está validada por el PO el **2026-11-13**. Se revisaron nuevamente las instrucciones, contextos disponibles, spec/tasks actuales, HUs y tareas relacionadas, código y pruebas citados. No se modificaron `spec.md` ni `tasks.md` y no se ejecutaron build, lint ni tests.

## Validaciones ✅

### Spec ↔ Tasks y trazabilidad CA
Las dos tareas tienen alcance identificable y la matriz cubre los siete criterios de aceptación de la spec; no se observan tareas sin criterio asociado.

| Criterio | Tareas | Evidencia/cobertura |
|---|---|---|
| CA-1 | EP03-HU03.1-T01 | Control desplegable «Tareas» con exactamente dos opciones. |
| CA-2 | EP03-HU03.1-T01 | Enlaces a `/tasks` y `/tasks/trash`; se preservan rutas, permisos, datos, contratos e interacciones existentes. |
| CA-3 | EP03-HU03.1-T02 | Panel superpuesto bajo el control y fuera del flujo del shell. |
| CA-4 | EP03-HU03.1-T01 | Semántica de menú, `aria-expanded`, foco, teclado, cierres y retorno del foco. |
| CA-5 | EP03-HU03.1-T01, EP03-HU03.1-T02 | Cierre por interacción/ruta, control activo y opción correspondiente activa; incluye `/tasks/:taskId/history`. |
| CA-6 | EP03-HU03.1-T02 | Patrón de `UserMenu` e identidad visual privada EP002 con referencia normativa explícita. |
| CA-7 | EP03-HU03.1-T02 | Verificación en 360×640 y 1280×720 CSS px, sin overflow horizontal ni panel fuera del viewport. |

T01 modifica `PrivateNavigation.tsx` y crea `PrivateNavigation.test.tsx`; T02 modifica `PrivateNavigation.css` y verifica estilos existentes sin cambiarlos. La prueba nueva no existe todavía, tal como corresponde a una tarea de creación; `UserMenu.test.tsx` sí existe como referencia.

### Arquitectura Backend, Acceso a Datos y EF Core
El alcance declarado es solo Frontend. No hay cambios en API, controladores, servicios, repositorios, `DbContext`, contratos, datos, permisos ni persistencia. Por tanto, DI, uso de repositorios, EF Core/Dapper, validadores, mappers, configuración de entidades y migraciones no aplican; no se detecta violación de capas ni necesidad de cambios backend. El diccionario Workspace confirma el dominio de tareas, pero no introduce trabajo de esquema para esta HU.

### Arquitectura Frontend y Convenciones
La modificación permanece en `src/layouts/`, junto al `PrivateNavigation` existente; el test se propone junto al módulo y sigue el patrón `*.test.tsx` de `UserMenu.test.tsx`. No se agregan componentes de feature, hooks, servicios API, types ni dependencias. La solución sigue React Router y CSS local existente, sin llamadas API directas.

### Rutas, permisos e interacciones existentes
- `App.tsx` declara `/tasks`, `/tasks/trash` y `/tasks/:taskId/history` como rutas privadas dentro de `PrivateAppLayout`; la autorización de Papelera permanece en las HUs y endpoints existentes.
- `PrivateNavigation.tsx` ya agrupa la sección con `useMatch('/tasks', end: false)`, por lo que incluye la ruta histórica. La spec CA-5 y T01 ahora especifican explícitamente mantener «Tareas» activa en `/tasks/:taskId/history`, «Papelera» activa solo en `/tasks/trash` y conservar el comportamiento actual de la ruta histórica.
- HU-02.5-T09/T10 establecen el acceso y la vista de Papelera; T01 declara mantener la navegación restante y no alterar reglas de autorización. La tarea no cambia los destinos de las demás opciones del shell.

### Accesibilidad, overlay e identidad visual
- `UserMenu.tsx` ofrece el patrón de referencia: botón con `aria-haspopup`/`aria-expanded`, roles `menu`/`menuitem`, foco inicial, navegación con flechas e Inicio/Fin, Escape con retorno del foco, cierre por clic exterior y cambio de ruta. Enter/Espacio activan el botón de forma nativa.
- `UserMenu.test.tsx` verifica `aria-expanded`, roles de menú, foco inicial, Escape y navegación básica; T01 amplía el plan de pruebas a flechas, Inicio/Fin, clic exterior, selección, cambio de ruta y rutas activas.
- `UserMenu.css` posiciona el panel absolutamente bajo el control y fuera del flujo. `PrivateAppLayout.css` coloca la navegación en el shell; T02 pide verificar que el panel no desplace navegación, contenido ni acciones.
- `PublicHomePage.css`/`PublicHomePage.tsx` son la referencia normativa declarada, y T02 la cita junto con `UserMenu.css`. T02 preserva expresamente `/`, `/login` y `/register`. RF03 y RF05 contienen la nota equivalente de identidad visual; la búsqueda en los RF y RNF disponibles confirma la directriz en esos documentos, sin crear requisitos numerados nuevos.

### Dependencias y aclaraciones contrastadas
- La dependencia a HU-02.8 ahora identifica la ruta completa `.github/specs/EP002-dashboard-privado-menu-funcional/HU-02.8-ajustes-menu-y-filtro-por-nombre/tasks.md` y el título «Mostrar el perfil propio y superponer el menú». Se verificó ese título en el origen. El otro paquete HU-02.8 reutiliza el ID T08 para una tarea distinta, pero la referencia completa de HU-03.1 ya no depende de un ID corto ambiguo.
- La spec mantiene la captura del PO como referencia de la conversación, indica que no está archivada en el repositorio y describe el estado actual y el cambio esperado. La carpeta de HU-03.1 contiene únicamente `spec.md`, `tasks.md` y este informe; la búsqueda local de imágenes no encontró una captura de la HU. El código de navegación y `UserMenu` aportan la evidencia local restante.
- La ruta histórica, la ausencia de captura en el repositorio y la dependencia exacta con ruta/título quedaron incorporadas en los archivos actuales; no se reabren como preguntas.

## Advertencias ⚠️

### Contextos especializados ausentes
La guía de `.github/agents/clarifier.md` enumera `.github/context/database.md`, `dependency-injection.md`, `frontend-architecture.md` y `frontend-standards.md`; esos cuatro archivos no existen. Se revisaron todos los contextos disponibles: `architecture.md`, `coding-standards.md` y los cuatro diccionarios de `.github/context/database/`. Para este alcance frontend los contextos ausentes de DI y base de datos no introducen una decisión pendiente; las convenciones relevantes se contrastaron con el código existente.

### Referencia visual no archivada localmente
No se puede hacer una comparación de píxeles con la captura mencionada porque no está en el repo. La spec ahora aclara que está en la conversación, resume el antes/después y fija como referencias locales `UserMenu` y la Home pública vigente; no constituye un bloqueo ni una pregunta al PO.

### Precisión de aserciones de prueba
T01 describe los comportamientos que deben probarse, pero su lista de aserciones no enumera por separado cada comprobación de apertura por clic/Enter/Espacio, valor de `aria-expanded`, roles, foco inicial y cardinalidad exacta de dos opciones. Estos comportamientos sí están en los criterios de aceptación de la propia tarea y de la spec. Al crear `PrivateNavigation.test.tsx`, conviene cubrirlos explícitamente para que la prueba no valide solo navegación/cierres.

## Bloqueantes ❌
Ninguno. No se proponen acceso a `DbContext` desde Controllers, servicios/repositorios nuevos sin DI, migraciones omitidas, dependencias de capa inválidas, inyección de implementaciones concretas ni cambios de rutas/permisos.

## Preguntas ❓
No quedan preguntas que requieran una decisión del PO. La spec aprobada el 2026-11-13 y sus aclaraciones actuales resuelven la ruta histórica, la localización de la captura y la identificación de la tarea de referencia.

## Acción requerida
La implementación puede continuar dentro de EP03-HU03.1-T01/T02. Las advertencias anteriores no bloquean; se recomienda reflejar en las pruebas las aserciones de accesibilidad indicadas. Esta revisión fue documental y estática: **no se ejecutaron build, lint ni tests**.

**Estado final:** ⚠️; **0 bloqueantes, 3 advertencias y 0 preguntas pendientes**.