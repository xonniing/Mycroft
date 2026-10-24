# Informe de Coherencia — HU-01.1

## Resumen Ejecutivo
- Estado general: ⚠️ **Sin bloqueantes; implementable con advertencias no bloqueantes.**
- Bloqueantes: 0.
- Advertencias: 2.
- Revisión vigente: 2026-10-24. Se cotejaron `spec.md`, `tasks.md`, las instrucciones del repositorio, los contextos disponibles, RF02 y las tareas relacionadas de HU-01.3.
- Validaciones reportadas para esta actualización: Vitest 20/20 en 4 archivos; lint y build frontend exitosos.
- CA-8/T03: las tareas especifican `launchBrowser` y URL inicial `/` para los perfiles `http` y `https`, retirada del ejemplo WeatherForecast, conservación del proxy `^/api` y comprobación HTTP/manual de la Home y del fallback SPA. Estas comprobaciones de T03 están planificadas; no se ejecutaron durante esta revisión.
- Playwright visual real en viewports de 320, 360, 390, 681, 720, 760, 820, 1024 y 1440 px: `document.scrollWidth <= document.documentElement.clientWidth` en todos; ninguna fila de capacidades desborda. Capturas móviles a 390 px confirmaron el layout.
- No se modificaron `spec.md`, `tasks.md`, código ni tests. El único archivo actualizado es este informe.

## Validaciones ✅

### Spec ↔ Tasks y trazabilidad CA
- ✅ La matriz de `tasks.md` asigna tareas a CA-1–CA-8 y FE-1. T01 establece el routing público; T02 construye la Home y cubre sus acciones y estados no disponibles; T03 cubre CA-8.
- ✅ CA-1–CA-5 tienen requisitos detallados en T01/T02, coherentes con la presentación en español, capacidades, seguridad, ausencia de enlaces legales/contacto y dirección visual confirmada por el PO.
- ✅ La modificación visual está especificada en `spec.md` y `tasks.md`: azul Azure con neutros y acentos pastel; bloque de seguridad centrado; y footer con marca, copyright y tagline.
- ✅ La sección de seguridad no muestra rótulo «IDENTIDAD/SEGURIDAD», logo ni CTA; el título y la descripción están centrados.
- ✅ El footer se presenta en tres columnas: logo a la izquierda, «© 2026 Mycroft» centrado y tagline a la derecha.
- ✅ Enlaces legales pendientes hasta recibir URLs aprobadas. No se proporcionaron destinos en esta revisión y CA-4 sigue prohibiendo inventarlos; no se añaden enlaces mientras tanto.
- ✅ En el estado actual, las acciones del hero están centradas; el encabezado e introducción del bloque de capacidades usan alineación centrada; y la lista de capacidades conserva su presentación en filas.
- ✅ El pie «UN MISMO HILO DE TRABAJO» ya no aparece. El footer conserva la marca M en la columna izquierda y la sección de seguridad no incluye logo; el punto amarillo del logo también se omite conforme a las tareas.
- ✅ La modificación tipográfica implementada en `PublicHomePage.css` queda reflejada coherentemente en spec y tareas: usa una pila sans serif de sistema (`-apple-system`, `BlinkMacSystemFont`, `Segoe UI`, `sans-serif`) y una jerarquía diferenciada de títulos, texto de apoyo y etiquetas. La referencia es la legibilidad de Notion, sin replicar su interfaz; la implementación no añade una fuente externa.
- ✅ El código ubica la Home en `src/features/publicHome/components/`, usa `Link` de React Router para `/register` y `/login` y no llama directamente a una API desde el componente.
- ✅ En la prueba de integración de Home se comprueban los destinos `/register` y `/login`; al activar el CTA de login aparece la pantalla «Iniciar sesión».
- ✅ FE-1: T02 especifica el estado de registro no disponible y el error cuando falla el servicio de login. La prueba verifica el mensaje al rechazarse `identityApi.login` con `IdentityApiError(0, ...)`, mantiene la pantalla de credenciales y no presenta autenticación exitosa. El flujo de `useAuthFlow` solo avanza a OTP si `login` resuelve correctamente.
- ✅ El comportamiento de `/register` muestra que el registro aún no está disponible y ofrece regresar a `/`; no simula un alta exitosa.
- ✅ Vitest reportado como exitoso: 20/20 pruebas en 4 archivos.
- ✅ Lint y build frontend reportados como exitosos.
- ✅ CA-5 — Validación responsive real con Playwright en anchos de 320, 360, 390, 681, 720, 760, 820, 1024 y 1440 px; el ancho de scroll del documento no supera el ancho del viewport en ninguno. Ninguna fila de capacidades desborda y las capturas a 390 px confirman el layout móvil.
- ✅ El resumen de archivos de T01/T02 es consistente: cuatro archivos preexistentes modificados y tres creados; `PublicHomePage.tsx` se crea en T01 y se amplía en T02.
- ✅ CA-8 queda cubierto por T03: ambos perfiles de desarrollo deben abrir el navegador en `/`; la raíz debe servir la SPA y renderizar la Home, y WeatherForecast no será la página de entrada.
- ✅ T03 define como validaciones ejecutables `dotnet build`, `dotnet test`, build/lint/test del cliente, y como validación manual separada el inicio con cada perfil, la respuesta HTTP de `/`, la Home renderizada y su recarga directa. No atribuye la comprobación manual a una prueba automatizada inexistente.
- ✅ La unidad de T03 es coherente: configura el punto de entrada del servidor de desarrollo y elimina la ruta/proxy de plantilla que deja de usarse, conservando el proxy de API y el fallback SPA existentes. Las eliminaciones son limpieza relacionada, aunque por sí solas no son necesarias para satisfacer CA-8.
- ✅ Conteo consolidado de rutas únicas en las tres tareas: 6 modificadas, 3 creadas y 3 eliminadas. T01 crea `PublicHomePage.tsx` y T02 la amplía; no se cuenta como un archivo preexistente modificado. T03 añade 2 modificaciones (`launchSettings.json`, `vite.config.ts`) y 3 eliminaciones (controlador, modelo y `.http` de WeatherForecast).

### Arquitectura y alcance
- ✅ T01/T02 implementan la Home en frontend; T03 se limita a configuración de desarrollo del host y Vite y a retirar artefactos de plantilla. Ninguna tarea introduce persistencia, acceso a datos ni servicios que requieran DI o migraciones.
- ✅ La Home y los tipos de ruta siguen el patrón feature-based disponible. La lógica de acceso reutiliza el servicio/API y el hook de autenticación existentes.
- ✅ RF02 distingue el dashboard operativo de esta Home pública; HU-01.3-T03 mantiene el placeholder sin grid, KPIs ni datos operativos.
- ✅ CA-6 y CA-7 aparecen en la trazabilidad de HU-01.1 y sus comportamientos detallados están asignados a tareas dependientes de HU-01.3.
- ✅ T03 modifica configuración de desarrollo del host .NET y de Vite, no agrega capas, acceso a datos ni dependencias de ejecución nuevas. El `Program.cs` existente conserva `UseDefaultFiles`, `UseStaticFiles` y `MapFallbackToFile("/index.html").AllowAnonymous()`; la tarea prohíbe duplicar o alterar ese fallback salvo que la validación detecte que no sirve la SPA.

### FE-1 — evaluación del bloqueo previo
- ✅ Se retira el bloqueo previo: ya no es correcto afirmar que falta cubrir el acceso. Hay evidencia tanto del CTA hacia `/login` como del fallo del servicio de login con mensaje y sin éxito simulado.
- ✅ La prueba simula indisponibilidad de la API, no un fallo de carga del módulo/ruta del navegador. En la implementación actual `/login` es una ruta declarada y el error comprobable de la acción es el fallo del servicio, que es el caso especificado en T02. Esta diferencia no justifica un bloqueo adicional para el alcance actual.

## Advertencias ⚠️

1. ⚠️ **CA-6/CA-7:** la matriz de HU-01.1 atribuye ambos criterios a T01, pero sus criterios detallados no incluyen redirección por sesión ni protección/placeholder de `/dashboard`. HU-01.3-T02/T03 sí los especifican y dependen del routing de T01; para aceptar esos criterios también deben completarse las tareas correspondientes de HU-01.3.
2. ⚠️ **Contexto frontend ausente:** no existen `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. Hay `architecture.md`, `coding-standards.md` e instrucciones feature-based; no se detecta una violación concreta atribuible a esta ausencia. `database.md` y `dependency-injection.md` tampoco existen como archivos individuales, pero no son aplicables al alcance frontend revisado; hay documentos bajo `.github/context/database/`.

## Bloqueantes ❌

- Ninguno.

## Preguntas ❓

- ❓ ¿Cuáles son las URLs legales aprobadas que el PO proporcionará? No se incluyeron todavía; CA-4 exige no inventar destinos y mantener los enlaces fuera de la página hasta recibirlas.

**Conclusión:** FE-1 queda cubierto por los criterios de T02 y las pruebas reportadas; CA-8 está trazado a T03 con criterios de configuración, build/tests y verificación HTTP/manual explícitos. Mezclar launch settings, el proxy Vite y la retirada del ejemplo WeatherForecast es una unidad de implementación coherente para preparar la Home como entrada de desarrollo y retirar la ruta de plantilla obsoleta. El conteo de archivos es correcto: 6 modificados, 3 creados y 3 eliminados. No hay bloqueantes. Se mantienen las dos advertencias existentes de CA-6/CA-7 y contextos frontend faltantes; los enlaces legales continúan pendientes según CA-4. La comprobación de arranque y navegación de T03 todavía debe realizarse al implementar.