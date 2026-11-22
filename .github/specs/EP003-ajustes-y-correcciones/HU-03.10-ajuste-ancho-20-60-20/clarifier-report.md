# Informe de Coherencia — HU-03.10

## Resumen Ejecutivo
- Estado general: ⚠️ (sin bloqueantes)
- Bloqueantes encontrados: 0
- Advertencias encontradas: 1
- La revisión incorpora la última actualización de T01: los cuatro viewports de inspección manual están enumerados explícitamente. T01 limita los cambios a `mycroft.client/src/App.css`.
- No se generaron ni ejecutaron tests. La tarea limita las verificaciones a inspección visual manual y `npm run build --prefix mycroft.client` / `npm run lint --prefix mycroft.client`; el script `test` es independiente y no está solicitado.

## Validaciones ✅

### Spec ↔ Tasks
- ✅ CA-1 a CA-6 se trazan a `EP003-HU03.10-T01`; no hay criterios sin tarea ni tareas ajenas al alcance.
- ✅ CA-2 y T01 requieren conjuntamente `viewport.width > 1366 px` **y** `viewport.height > 768 px` para aplicar el 60%. La condición no está formulada como alternativa.
- ✅ CA-3 y T01 preservan el 100% para ancho `<= 1366 px` y el 80% para ancho `> 1366 px` con altura `<= 768 px`. La excepción de 60% queda limitada a la condición combinada.
- ✅ CA-1, CA-4 y T01 excluyen `/login` y `/register`. En `App.tsx`, esas rutas renderizan `AuthPage`/`RegistrationPage`, no `PublicHomePage` ni `PrivateAppLayout`; sus estilos no están entre los archivos objetivo.
- ✅ CA-5 y T01 limitan el cambio a presentación de ancho y prohíben alterar rutas, permisos, datos, contratos e interacciones. No se proponen columnas laterales con contenido.
- ✅ CA-6 y T01 preservan la identidad visual privada de EP002 y citan la Home pública normativa; el cambio visual se restringe al ancho. La nota equivalente de identidad está en la propia spec; no se requiere modificar RF/RNF para esta tarea.
- ✅ T01 enumera la inspección manual de 1600×900 (60%), 1600×768 (80%), 1366×900 (100%) y 390×844 (100%); estos casos cubren el breakpoint combinado y ambas ramas de fallback, incluido móvil.
- ✅ El único archivo indicado para modificar es `mycroft.client/src/App.css`. T01 no incluye generación ni ejecución de tests; tampoco se generaron ni ejecutaron tests durante esta revisión. El script `test` es independiente de build y lint.

### Factibilidad de Frontend
- ✅ `App.tsx` sitúa las rutas privadas bajo `PrivateAppLayout`; ajustar el shell alcanza las páginas privadas incluidas sin cambiar su enrutado.
- ✅ Los CSS actuales de Home pública y shell privado mantienen paletas, marca y fuentes alineadas; T01 no propone cambios a esos elementos ni a sus componentes TSX.
- ✅ En `App.css`, `#root:has(.public-home)` y `#root:has(.private-app)` tienen `width: 80%`, `margin: 0 auto`, sin padding ni borde; ambos shells (`.public-home` y `.private-app`) miden 100% de su padre. Como el padre es `body` con margen 0 y ancho del viewport, declarar 60% en `#root` produce un 60% real del viewport, centrado y con 20% libre a cada lado.
- ✅ El `@media (max-width: 1366px)` actual conserva 100% en ancho `<= 1366px`. Si no se aplica la regla nueva de 60% cuando la altura es `<= 768px`, el 80% actual se conserva para `width > 1366px` con altura `<= 768px`. La regla nueva debe estar condicionada simultáneamente por ancho `> 1366px` y alto `> 768px`.
- ✅ `main.tsx` carga `index.css` y `App.tsx` importa `App.css`; los selectores de `App.css` tienen especificidad suficiente para definir el ancho de Home y privado frente a las reglas genéricas de `index.css`. No se requieren cambios a los shells.
- ✅ `App.tsx` separa las rutas `/login` y `/register` de Home y layout privado. `AuthLayout` renderiza `.auth-page`, objetivo de reglas propias de autenticación; ninguno de los dos selectores de ancho de T01 coincide con esas páginas. T01 limita los archivos modificados a `App.css`.
- ✅ La nota de T01 delimita la inspección manual al breakpoint combinado, viewports fuera de él y móvil, y solicita build y lint. No incluye generación ni ejecución de tests. `package.json` confirma que `test` es un script independiente (`vitest run`), no parte de build ni lint.
- ✅ No se ejecutó ninguna validación durante esta revisión; no se generaron ni ejecutaron tests.
- ✅ No hay cambios backend, de persistencia, DI ni de API en esta HU; las verificaciones de arquitectura backend no aplican.

## Advertencias ⚠️

1. ⚠️ **Contextos especializados ausentes:** no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`, requeridos por la guía del clarifier. Sí existen y se consultaron [`architecture.md`](../../../context/architecture.md) y [`coding-standards.md`](../../../context/coding-standards.md); los documentos disponibles no definen guías frontend especializadas. La ausencia no bloquea esta tarea de presentación, limitada a CSS.

## Bloqueantes ❌
- Ninguno.

## Preguntas ❓
- No quedan preguntas funcionales pendientes: umbrales, alcance, exclusiones y reglas de fallback están definidos en la spec.

---

**Acción requerida:** mantener el cambio exclusivamente en `App.css` y limitar el 60% a la conjunción de ambos umbrales. T01 ya enumera los cuatro viewports de inspección manual; no generar ni ejecutar tests.