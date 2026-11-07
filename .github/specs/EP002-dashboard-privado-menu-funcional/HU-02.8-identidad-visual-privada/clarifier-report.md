# Informe de Coherencia — HU-02.8 Identidad visual de las vistas privadas

## Resumen Ejecutivo
- Revisión actualizada: 2026-11-07, tras implementar HU-02.8 y completar el code review.
- Estado general: ⚠️ Implementación y revisión completadas; no quedan bloqueantes y permanece una advertencia documental de contexto no disponible.
- Bloqueantes encontrados: 0.
- Advertencias documentales abiertas: 1 (la referencia inexistente del analyzer se resolvió en T05).
- Criterios: CA-1 a CA-6 tienen tareas trazables y criterios verificables.
- Alcance: las seis rutas privadas actuales de EP002 y las vistas/placeholder futuros están contemplados; las rutas privadas actuales y las tres rutas públicas se verifican en ambos viewports.
- Estimación: 12 tareas de 1-2 horas cada una; el total de 12-24 horas declarado es consistente.

## Validaciones ✅

### A) Spec ↔ Tasks
| Criterio | Tareas y resultado |
|---|---|
| CA-1 | T01-T04: shell y vistas privadas adoptan la referencia visual normativa. |
| CA-2 | T01-T03 cubren shell, vistas y placeholders actuales; T05-T12 mantienen la regla para vistas y placeholders futuros mediante agentes y requisitos. |
| CA-3 | T01-T04 preservan rutas, permisos, contratos HTTP, datos, reglas de negocio, contenido e interacciones. |
| CA-4 | T01-T04 trazan la usabilidad responsive; T02-T04 exigen explícitamente 360×640 y 1280×720 CSS px sin solapamiento ni overflow horizontal. |
| CA-5 | T05-T06 cubren los seis agentes existentes; T07-T10 cubren RF01-RF17; T11-T12 cubren RNF01-RNF06. T05 exige continuidad en agentes y requisitos futuros. |
| CA-6 | T04 verifica las seis rutas privadas actuales y las rutas públicas `/`, `/login` y `/register` en ambos viewports. |

- ✅ La tabla de trazabilidad de `tasks.md` asigna cada CA; no se detectan tareas sin criterio asociado.
- ✅ T01 especifica que los cambios a `App.css` e `index.css` no deben alterar visual ni funcionalmente `/`, `/login` o `/register`.
- ✅ T04 pide comparar cada ruta pública con su propia apariencia previa y comportamiento, mientras reserva `PublicHomePage.css`/`PublicHomePage.tsx` como referencia normativa únicamente para las vistas privadas. `AuthLayout.css` es referencia secundaria, subordinada a la Home pública para el estilo privado.
- ✅ La documentación requerida se agrega como notas normativas no numeradas, sin crear RF/RNF, IDs ni arquitectura visual nueva.

### B) Tasks ↔ Arquitectura Backend
- ✅ No hay tareas backend ni cambios de Domain, Application, Infrastructure, API o persistencia; los controles de capas no aplican.

### C) Tasks ↔ Arquitectura Frontend
- ✅ Los cambios se limitan a CSS de shell/layout/features ya existentes; no se introducen componentes, hooks, servicios API ni types nuevos.
- ✅ `App.tsx` confirma las rutas privadas actuales: `/dashboard`, `/tasks`, `/tasks/:taskId/history`, `/calendar`, `/time-tracking` y `/profile`. T04 las incluye todas.
- ✅ T01 comparte estilos de placeholder para vistas provisionales; T05-T12 establecen la regla para las vistas EP002 futuras sin anticipar funcionalidad.
- ✅ T04 incluye la Home pública, login y registro en la revisión de regresiones, distinguiendo la apariencia propia de cada ruta pública de la referencia visual de las vistas privadas.

### D) Tasks ↔ Convenciones
- ✅ Se reutilizan hojas de estilo y estructura existentes; no se crean abstracciones o elementos con convenciones de nombres nuevas.

### E-I) Datos, EF Core, DI, validaciones y mappers
- ✅ No se modifica acceso a datos, entidades, DbContext, migraciones, servicios, repositorios, DI, DTOs ni validadores; estos ejes no aplican.

### J) Documentación
- ✅ El inventario actual comprobado contiene seis agentes: `analyzer.md`, `decomposer.md`, `clarifier.md`, `full-stack-implementer.md`, `code-reviewer.md` y `unit-tester.md`. T05-T06 los reparten sin omisiones.
- ✅ Se encontraron 17 archivos RF y 6 archivos RNF; T07-T12 los cubren en los rangos RF01-RF17 y RNF01-RNF06.
- ✅ T05 exige que las instrucciones globales preserven la regla en agentes y RF/RNF futuros. Las tareas documentales no crean funciones/API que requieran JSDoc, XML comments o Swagger.

### K) Gaps Técnicos, estimaciones y dependencias
- ✅ Las rutas de referencia principales existen: Home pública, layout privado, páginas de dashboard/tareas y HU-02.1. La comprobación de rutas en `App.tsx` confirma seis privadas y tres públicas (`/`, `/login`, `/register`).
- ✅ La referencia responsive de 360×640 y 1280×720 CSS px está aprobada por el PO en HU-02.1 y se reutiliza en T02-T04.
- ✅ Dependencias acíclicas: T01 no tiene dependencias; T02 y T03 dependen de T01; T04 depende de T01-T03; T05 y T06 no tienen dependencias; T07-T12 dependen de T05.
- ✅ Las 12 estimaciones individuales son 1-2 horas; suman 12-24 horas, igual que el resumen de `tasks.md`.
- ✅ T04 solicita verificación visual y build/lint, no crear infraestructura ni suites nuevas. El método de navegador y los viewports están documentados en HU-02.1.
- ✅ No se requieren cambios de logging, errores, datos o entidades.

## Advertencias ⚠️
1. **Contexto no disponible:** no existen `.github/context/database.md`, `.github/context/dependency-injection.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Se leyeron todos los contextos presentes: `architecture.md`, `coding-standards.md` y los cuatro documentos bajo `.github/context/database/`. El faltante no bloquea esta HU de frontend/documentación; las convenciones frontend aplicables están descritas en `coding-standards.md`.
2. **Referencia inexistente en el agente analyzer — resuelta:** T05 retiró la referencia obligatoria a `.github/specs/_index.md` de `.github/agents/analyzer.md`; no se creó ni se presupuso el archivo.

## Bloqueantes ❌
- Ninguno. No hay violaciones de arquitectura, acceso a DbContext, cambios de persistencia ni omisiones aplicables de DI o migraciones.

## Preguntas ❓
- Ninguna pendiente según la validación del PO registrada en `spec.md`.

## Cambios frente al informe anterior
- ✅ Cerrada la advertencia de protección pública: T01 incluye `/register` además de `/` y `/login`.
- ✅ Cerrada la advertencia de comparación: T04 contrasta `/`, `/login` y `/register` con su propia apariencia previa; la Home pública queda como referencia normativa solo para vistas privadas.
- ✅ La advertencia del agente analyzer sobre `.github/specs/_index.md` quedó resuelta; permanece solo la advertencia de contextos opcionales ausentes.

---

## Verificación posterior a implementación — 2026-11-07
- T01-T12 completadas; las 50 comprobaciones de `tasks.md` se marcaron tras verificar documentación, código y criterios visuales.
- `npm run build --prefix mycroft.client`: correcto.
- `npm run lint --prefix mycroft.client`: correcto.
- `npm test --prefix mycroft.client -- --run`: 10 archivos y 57 tests aprobados.
- `git diff --check`: correcto; Git solo advirtió que normalizará LF a CRLF en `mycroft.client/src/index.css`.
- Verificación en navegador con respuestas de API simuladas localmente: seis rutas privadas (`/dashboard`, `/tasks`, `/tasks/{taskId}/history`, `/calendar`, `/time-tracking`, `/profile`) y tres públicas (`/`, `/login`, `/register`) a 360×640 y 1280×720 CSS px. No hubo overflow horizontal; las privadas montaron la shell esperada y las públicas se mantuvieron fuera de ella.
- En `/tasks` a 360×640, los filtros/acciones no se solapan y el grid desplaza su contenido internamente (313 px visibles, 620 px de contenido); no causa overflow de página. En desktop tampoco hubo overflow.
- La navegación por teclado en el enlace «Volver a tareas» muestra outline visible de 3 px. El hover del grid usa la paleta azul/blanca privada.
- Los cambios de CSS global se limitan a selectores del shell privado; no se modificaron hojas de estilo públicas ni rutas, permisos, contratos o flujos funcionales.

**Estado final**: implementación lista, sin bloqueantes. Permanece únicamente la advertencia no bloqueante de contextos opcionales ausentes descrita arriba.

## Code Review — 2026-11-07
- Estado del reviewer: ⚠️ CON OBSERVACIONES.
- Hallazgos: 0 bloqueantes, 1 advertencia no bloqueante (contextos opcionales ausentes; coincide con la advertencia ya registrada), 0 sugerencias.
- Criterios CA-1 a CA-6: aceptados. Para CA-4 y CA-6 el reviewer tomó como evidencia la verificación visual previa documentada en este informe; no la repitió durante su revisión.
- `dotnet build Mycroft.slnx`: correcto.
- `npm run build --prefix mycroft.client`: correcto.
- `npm run lint --prefix mycroft.client`: correcto.
- Tests frontend: 10 archivos, 57 tests aprobados.
- Tests backend (`tests/Unit/Mycroft.Server.UnitTests.csproj`): 43 tests aprobados.
- `git diff --check`: correcto; se observó únicamente el aviso de normalización LF/CRLF en `mycroft.client/src/index.css`.
- Migraciones: no ejecutadas.
- El code-reviewer no modificó archivos.

**Cierre de HU-02.8**: implementada y revisada. Sin bloqueantes; queda una observación documental no bloqueante por los contextos opcionales ausentes.