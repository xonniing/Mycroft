# Informe de Coherencia — HU-01.4

## Revisión vigente — 2026-10-31 (spec aprobada el 2026-10-30)

### Resumen ejecutivo
- Estado general: ✅ **Planificación coherente y apta para iniciar implementación**. La dependencia técnica de T03 respecto a OTP/SMTP no bloquea según el código local actual.
- Bloqueantes actuales para iniciar implementación: **0**.
- El workflow se reconstruyó para configurar secretos runtime, desplegar por digest y esperar/verificar revisión, tráfico y la SPA en `GET /`.
- La validación local de YAML, Bash y el build de SPA pasaron; la sonda SQL temporal compiló sin conectarse a producción. No se ejecutó el despliegue en Azure, por lo que T03-T06 no se declaran completadas.

### Trazabilidad CA ↔ tareas activas
| Criterio | Cobertura |
|---|---|
| CA-1 | T03 |
| CA-2 | T03 |
| CA-3 | T03 |
| CA-4 | T03-T05 |
| CA-5 | T04 |
| CA-6 | T04-T05 |
| CA-7 | T05 |
| CA-8 | T05 |
| CA-9 | T04-T05 |
| CA-10 | T03, T05 |
| CA-11 | T06 |
| CA-12 | T03 |
| CA-13 | T03 |

T03 configura secretos runtime y retira cualquier aplicación de migraciones. T04 identifica imagen/revisión por SHA completo y digest. T05 exige readiness, tráfico y smoke test de SPA en `/`. T06 impone los mismos gates en `workflow_dispatch`. Cobertura íntegra y sin tareas activas ajenas.

### Tareas legacy y activas
- **Legacy T01-T02:** no ejecutar en su redacción anterior; requieren OTP/HMAC/SMTP y no verifican suficientemente la revisión nueva.
- **Grafo activo declarado en tasks:** T03 depende de EP00-HU005-T20; T04 → T03; T05 → T04; T06 → T03/T04/T05. No hay ciclos.
- **Verificación actual de la dependencia:** en el código local inspeccionado no quedan referencias OTP/HMAC ni SMTP, y `Infrastructure/DependencyInjection.cs` ya no registra ni valida esas opciones. La condición técnica que motivaba el bloqueo previo de T03 está satisfecha en este checkout; no es un bloqueante real para iniciar T03.
- El cierre formal de EP00-HU005-T18/T19/T20 y sus builds/tests no se verificó en este informe. Esto limita afirmar que la HU-00.5 esté completamente validada, pero no contradice la evidencia del runtime presente ni bloquea T03 por OTP/SMTP.

### Contrato de despliegue y gates externos de producción
- La revisión del commit debe estar aprovisionada/activa, recibir tráfico e identificarse por SHA/digest antes de declarar verde el workflow.
- `GET /` debe devolver HTTP 200 y servir el root SPA y bundle del commit desplegado. Debe fallar para WeatherForecast, contenido anterior/no-SPA o respuesta fallida. `workflow_dispatch` debe recorrer los mismos gates.
- El workflow no ejecuta ni aplica migraciones, incluso si la base de producción requiere cambios de esquema.
- **Provisionamiento externo aún no verificado:** Actions Secrets `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `MYCROFT_JWT_ACTIVE_PRIVATE_KEY_PEM` y `MYCROFT_CONNECTION_STRING`; Actions Variables `MYCROFT_JWT_ISSUER`, `MYCROFT_JWT_AUDIENCE`, `MYCROFT_JWT_ACTIVE_KEY_ID`; federación/permisos OIDC, ACR, Container App, grupo de recursos, ingress/tráfico y base de datos accesible. La clave RSA privada debe cumplir `JwtOptions` (mínimo 3072 bits). Los valores se provisionan en almacenes seguros, nunca se versionan o comparten por chat.
- Son gates operativos para ejecutar y verificar producción. No se verificó estado remoto de GitHub/Azure.

### Código y contexto contrastados
`Mycroft.Server/Infrastructure/DependencyInjection.cs` registra y valida `JwtOptions` con `ValidateOnStart`; no contiene registros ni validaciones de OTP/SMTP. La búsqueda de `Otp|OTP|Hmac|HMAC|Smtp|SMTP` en `Mycroft.Server/**` no devuelve coincidencias. Por tanto, el código presente no requiere OTP/SMTP para iniciar.

El workflow actualizado etiqueta con el SHA completo y despliega por digest, usa referencias `secretref`, no aplica migraciones y contiene gates de revisión/tráfico y smoke test de HTML/bundle. `JwtOptions` define los parámetros runtime y valida la clave al arrancar; la aplicación sirve la SPA mediante static files/fallback. La verificación contra Azure y la respuesta pública siguen pendientes.

No existen contextos separados `database.md`, `dependency-injection.md`, `frontend-architecture.md` ni `frontend-standards.md`. Se leyeron instrucciones, arquitectura, estándares, spec/tasks, workflow, Dockerfile, Program.cs y opciones JWT.

### Bloqueantes, advertencias y preguntas
- **Advertencia de verificación:** T05 debe demostrar que la petición pública llega a la revisión del commit y no limitarse a comprobar que existe una revisión saludable; conservar evidencia sin secretos.
- **Advertencia de verificación:** no se ejecutaron build/tests ni se confirmó el cierre formal de EP00-HU005-T18/T19/T20. La conclusión sobre OTP/SMTP se limita a búsqueda estática y al DI del código local.
- **Preguntas al PO:** ninguna. Se acepta interrupción temporal y el workflow no ejecutará migraciones.

### Gate y siguiente paso
**Gate: implementación local validada; despliegue en Azure pendiente.** La dependencia OTP/SMTP no bloquea T03 en el código local inspeccionado. El siguiente paso es ejecutar el workflow desde GitHub y obtener evidencia de OIDC/ACR, conexión SQL, readiness, tráfico y `GET /` exitosos antes de declarar T03-T06 completadas.