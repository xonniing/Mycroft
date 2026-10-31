# Tareas — HU-01.4 Despliegue de revisión de producción verificable

## Resumen vigente (spec 2026-10-30)
- Tareas históricas: T01-T02 preservadas abajo; sus referencias OTP/SMTP y HMAC quedan supersedidas.
- Tareas activas nuevas: 4 (T03-T06); estimación: 4-8 horas (0.5-1 día laborable).
- Capa afectada: GitHub Actions y despliegue de Azure Container Apps; solo se modifica `.github/workflows/deploy-aca.yml` al implementar.
- No se crea ni aplica ninguna migración SQL desde el workflow.
- No se requieren OTP, HMAC, SMTP ni proveedor de correo.
- La spec está aprobada para implementación por el PO (2026-10-30); el workflow requiere secretos runtime y gates de revisión/tráfico y smoke test de `/`.

## Trazabilidad de criterios

| Criterio | Tareas vigentes |
|---|---|
| CA-1 | EP001-HU-01.4-T03 |
| CA-2 | EP001-HU-01.4-T03 |
| CA-3 | EP001-HU-01.4-T03 |
| CA-4 | EP001-HU-01.4-T03, T04, T05 |
| CA-5 | EP001-HU-01.4-T04 |
| CA-6 | EP001-HU-01.4-T04, T05 |
| CA-7 | EP001-HU-01.4-T05 |
| CA-8 | EP001-HU-01.4-T05 |
| CA-9 | EP001-HU-01.4-T04, T05 |
| CA-10 | EP001-HU-01.4-T03, T05 |
| CA-11 | EP001-HU-01.4-T06 |
| CA-12 | EP001-HU-01.4-T03 |
| CA-13 | EP001-HU-01.4-T03 |

## Tabla de contenidos
- [Configuración de despliegue](#configuración-de-despliegue)

## Historial de tareas previas (T01-T02; referencia, no ejecutar)

El workflow actual escucha `push` a `master` y `workflow_dispatch`, publica etiquetas `latest` y SHA corto, aplica migraciones y pasa la cadena de conexión directamente como variable de entorno. No espera ni identifica la revisión activa, no verifica tráfico ni comprueba `/`. Las tareas antiguas se mantienen abajo para trazabilidad, pero los valores HMAC/SMTP y sus requisitos ya no pertenecen a la spec.

| Tarea histórica | Estado observado | Tratamiento vigente |
|---|---|---|
| T01 | Parcial/obsoleta: flujo de despliegue existente, pero los secretos se pasan directamente y se exigen OTP/SMTP | Reemplazada por T03 y T04; no implementar HMAC/SMTP. |
| T02 | No implementada: no hay gate de revisión ni smoke test de raíz | Reemplazada por T05 y T06. |

El detalle histórico que sigue no forma parte del backlog ejecutable.

## Configuración de despliegue

### [EP001-HU-01.4-T01] [Configuración] Provisionar configuración de runtime como secretos de Container Apps

**Capa**: GitHub Actions / Azure Container Apps  
**Tipo Azure DevOps**: Task  
**Dependencias**: Ninguna  
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-5, CA-6  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/workflows/deploy-aca.yml`

**Descripción**:
Actualizar el workflow existente para transferir la configuración de producción a Azure Container Apps sin convertir secretos en variables de entorno visibles. Consumir estos GitHub Actions Secrets: `MYCROFT_JWT_ACTIVE_PRIVATE_KEY_PEM`, `MYCROFT_OTP_HMAC_KEY_BASE64` y el ya existente `MYCROFT_CONNECTION_STRING`. Consumir como GitHub Actions Variables los valores no secretos: `MYCROFT_JWT_ISSUER`, `MYCROFT_JWT_AUDIENCE`, `MYCROFT_JWT_ACTIVE_KEY_ID`, `MYCROFT_SMTP_HOST`, `MYCROFT_SMTP_PORT` y `MYCROFT_SMTP_FROM_ADDRESS`.

Crear o actualizar los secretos de Container Apps para la clave JWT, la clave HMAC OTP y la conexión SQL; configurar `Authentication__Jwt__ActivePrivateKeyPem`, `Authentication__Otp__HmacKeyBase64` y `ConnectionStrings__DefaultConnection` como referencias a dichos secretos. Configurar los valores restantes con los nombres de entorno que consume `JwtOptions`, `OtpSecurityOptions` y `SmtpEmailOptions`; habilitar TLS y omitir usuario/contraseña SMTP, dado que el relay corporativo autentica por red. No generar la clave privada en el workflow ni imprimir valores secretos. Los secretos y variables de GitHub deben provisionarse en la configuración del repositorio antes de ejecutar el despliegue; no se versionan sus valores.

**Criterios de aceptación**:
- [ ] Los valores de runtime coinciden con las claves de configuración enlazadas en `Mycroft.Server` y satisfacen las validaciones actuales de JWT, OTP y SMTP.
- [ ] La clave privada JWT y la clave HMAC se guardan en GitHub Actions Secrets; sus valores se crean/actualizan como secretos de Azure Container Apps y se exponen al contenedor mediante referencias `secretref`.
- [ ] La cadena `MYCROFT_CONNECTION_STRING` existente deja de exponerse como valor directo de variable de entorno y se configura mediante secreto y referencia de runtime.
- [ ] Issuer, Audience, ActiveKeyId y los valores no secretos del relay SMTP se obtienen de GitHub Actions Variables; TLS queda habilitado y no se configuran credenciales SMTP.
- [ ] La clave privada y la HMAC mantienen sus formatos y mínimos exigidos por la aplicación: RSA privada de al menos 3072 bits y HMAC Base64 de al menos 32 bytes.
- [ ] El workflow no imprime los valores de secretos ni los añade a archivos versionados.
- [ ] La configuración YAML del workflow es válida.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.4-configuracion-segura-produccion/spec.md`
- `.github/workflows/deploy-aca.yml`
- `Mycroft.Server/Program.cs`
- `Mycroft.Server/Infrastructure/DependencyInjection.cs`
- `Mycroft.Server/Infrastructure/Security/JwtOptions.cs`
- `Mycroft.Server/Infrastructure/Security/OtpSecurityOptions.cs`
- `Mycroft.Server/Infrastructure/Integrations/Email/SmtpEmailOptions.cs`

### [EP001-HU-01.4-T02] [Refactorización] Validar revisión de producción y contenido de la Home tras el despliegue

**Capa**: GitHub Actions / Azure Container Apps  
**Tipo Azure DevOps**: Task  
**Dependencias**: EP001-HU-01.4-T01  
**Criterios de aceptación cubiertos**: CA-6, CA-7, CA-8, CA-9  
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/workflows/deploy-aca.yml`

**Descripción**:
Extender el workflow para esperar, con un límite de tiempo, a que la revisión desplegada esté provisionada y ejecutándose. Una vez lista, obtener el FQDN de ingress de Azure Container Apps y realizar una comprobación HTTP de `/`. El workflow debe fallar si la revisión no llega al estado operativo, si la ruta raíz no responde correctamente o si la respuesta corresponde a la página de ejemplo WeatherForecast. No imprimir valores de configuración. No exigir que la revisión anterior conserve tráfico; si no hay una revisión operativa, se acepta la interrupción temporal aprobada por el PO. La verificación visual final de la Home se realiza manualmente en la URL de producción tras el smoke test.

**Criterios de aceptación**:
- [ ] El workflow espera la revisión nueva hasta que esté operativa o hasta que venza un tiempo máximo definido.
- [ ] Si la revisión no inicia, el workflow termina en fallo con un diagnóstico que identifique la revisión sin revelar secretos.
- [ ] Tras iniciar, `GET /` responde HTTP 200 y el documento contiene el punto de montaje de la SPA y su bundle cliente.
- [ ] La comprobación falla si el contenido servido identifica WeatherForecast como página de entrada.
- [ ] El resultado del workflow solo es exitoso cuando pasan la comprobación de revisión y el smoke test de `/`.
- [ ] Una comprobación manual en navegador confirma que la URL de producción muestra la Home pública y los accesos a registro/login.
- [ ] No se añade ni modifica un endpoint de salud o de negocio; la validación usa el ingress y la ruta `/` existentes.

**Contexto a leer**:
- `.github/context/architecture.md`
- `.github/context/coding-standards.md`
- `.github/copilot-instructions.md`
- `.github/specs/EP001-home-publica-registro-acceso/HU-01.4-configuracion-segura-produccion/spec.md`
- `.github/workflows/deploy-aca.yml`
- `Dockerfile`
- `Mycroft.Server/Program.cs`
- `mycroft.client/index.html`
- `mycroft.client/src/App.tsx`

---

**Advertencia de contexto**: no existen `.github/context/dependency-injection.md`, `.github/context/database.md`, `.github/context/frontend-architecture.md` ni `.github/context/frontend-standards.md`. No afectan a estas tareas de CI/CD; la conexión SQL se conserva como configuración de runtime y no se modifican esquemas ni acceso a datos.

## Descomposición vigente — tareas activas

### [EP001-HU-01.4-T03] [Configuración] Provisionar secretos runtime y retirar migraciones del workflow

**Capa**: GitHub Actions / Azure Container Apps<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP00-HU005-T20 (retirada de dependencias OTP/SMTP); EP00-HU005-T09 histórico implementado; configuración JwtOptions existente<br>
**Criterios de aceptación cubiertos**: CA-1, CA-2, CA-3, CA-4, CA-10, CA-12, CA-13<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/workflows/deploy-aca.yml`
- Referencia de configuración existente: `Mycroft.Server/Infrastructure/Security/JwtOptions.cs`
- Referencia de configuración existente: `Mycroft.Server/Program.cs`

**Descripción**:
Usar GitHub Actions Secrets `MYCROFT_JWT_ACTIVE_PRIVATE_KEY_PEM` y `MYCROFT_CONNECTION_STRING`, además de los secretos OIDC de Azure ya usados. Usar valores no secretos `MYCROFT_JWT_ISSUER`, `MYCROFT_JWT_AUDIENCE` y `MYCROFT_JWT_ACTIVE_KEY_ID` desde GitHub Actions Variables. Crear/actualizar secretos en Container Apps y mapear `Authentication__Jwt__ActivePrivateKeyPem` y `ConnectionStrings__DefaultConnection` mediante referencias runtime `secretref`; configurar issuer, audience y key ID como valores no secretos. Eliminar del workflow el setup de .NET/EF CLI/restore y el paso `dotnet ef database update`; no introducir migraciones, HMAC, OTP ni SMTP.

**Criterios de aceptación**:
- [ ] La clave privada JWT y la cadena SQL son Actions Secrets y se entregan al contenedor solo mediante secretos y referencias de Container Apps.
- [ ] Issuer, Audience y ActiveKeyId se configuran con las claves de entorno que enlaza `JwtOptions`; ningún secreto se añade a archivos versionados.
- [ ] No se imprime valor de secreto ni se habilita trace de shell que pueda revelarlo.
- [ ] El workflow no instala EF CLI, no ejecuta `dotnet ef database update` ni comandos equivalentes.
- [ ] La configuración requerida ausente o inválida hace fallar el arranque/despliegue sin revelar sus valores.
- [ ] No se exige OTP, HMAC, SMTP ni proveedor de correo para la revisión.
- [ ] El YAML del workflow es válido.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-01.4; `Mycroft.Server/Infrastructure/Security/JwtOptions.cs`; `Mycroft.Server/Program.cs`; `.github/workflows/deploy-aca.yml`.

### [EP001-HU-01.4-T04] [Refactorización] Publicar y desplegar imagen ligada al commit

**Capa**: GitHub Actions / Azure Container Apps<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP001-HU-01.4-T03<br>
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-9<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/workflows/deploy-aca.yml`
- Consultar: `Dockerfile`

**Descripción**:
Construir y publicar el contenedor identificado por el SHA completo `${{ github.sha }}` y obtener el digest de la imagen publicada. Desplegar la imagen por digest y conservar el tag SHA como referencia legible del commit; identificar de forma inequívoca la revisión creada para ese commit. Eliminar el tag móvil `latest` como identidad de despliegue. Los triggers `push` a `master` y `workflow_dispatch` deben utilizar la misma secuencia de build y despliegue.

**Criterios de aceptación**:
- [ ] Cada ejecución produce un tag con SHA completo del commit y registra el digest de imagen sin secretos.
- [ ] La revisión despliega la imagen por digest, no una etiqueta mutable.
- [ ] El workflow conserva el SHA, digest e identificador de revisión para los gates posteriores.
- [ ] Un build/push exitoso no marca por sí solo el workflow como exitoso.
- [ ] Build y despliegue no exponen valores secretos en logs.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; spec HU-01.4; `.github/workflows/deploy-aca.yml`; `Dockerfile`.

### [EP001-HU-01.4-T05] [Creación] Esperar tráfico y validar la SPA desplegada en /

**Capa**: GitHub Actions / Azure Container Apps<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP001-HU-01.4-T04<br>
**Criterios de aceptación cubiertos**: CA-4, CA-6, CA-7, CA-8, CA-9, CA-10<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/workflows/deploy-aca.yml`
- Consultar: `Dockerfile`
- Consultar: `mycroft.client/index.html`

**Descripción**:
Esperar con timeout a la revisión asociada al SHA hasta que esté activa, provisionada correctamente y ejecutándose. Comprobar que esa revisión tiene tráfico asignado y que la validación no termina atendida por una revisión anterior; no se exige un porcentaje fijo de distribución ni conservar tráfico en una revisión anterior. Construir en el runner el cliente del mismo commit; hacer `GET /` a la URL pública y verificar HTTP 200, el root de SPA y que el index/bundle servido coincide con el build actual. Fallar para WeatherForecast, documento no SPA, contenido anterior, bundle distinto, status no exitoso o timeout. No crear endpoint de health ni migrar datos.

**Criterios de aceptación**:
- [ ] El workflow localiza la revisión por SHA/digest y espera hasta estado activo, aprovisionado y running, o termina por timeout.
- [ ] La revisión del commit tiene tráfico asignado y la comprobación acredita que la solicitud de smoke test llega a esa revisión, no a una revisión anterior.
- [ ] `GET /` devuelve HTTP 200, contiene el punto de montaje de SPA y referencia el bundle del build de ese mismo commit.
- [ ] El smoke test falla ante WeatherForecast, HTML/bundle antiguo o ajeno a la SPA, respuesta fallida o ausencia de tráfico de la revisión esperada.
- [ ] Diagnósticos identifican commit/revisión sin valores secretos; no se añade endpoint de negocio/health.
- [ ] El workflow solo queda verde tras pasar readiness, tráfico y smoke test.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-01.4; `.github/workflows/deploy-aca.yml`; `Dockerfile`; `mycroft.client/index.html`; `Mycroft.Server/Program.cs`.

### [EP001-HU-01.4-T06] [Configuración] Aplicar los mismos gates a workflow_dispatch

**Capa**: GitHub Actions / Azure Container Apps<br>
**Tipo Azure DevOps**: Task<br>
**Dependencias**: EP001-HU-01.4-T03, EP001-HU-01.4-T04, EP001-HU-01.4-T05<br>
**Criterios de aceptación cubiertos**: CA-4, CA-5, CA-6, CA-7, CA-8, CA-9, CA-10, CA-11, CA-12, CA-13<br>
**Estimación**: 1-2 horas

**Archivos**:
- Modificar: `.github/workflows/deploy-aca.yml`

**Descripción**:
Verificar que la ejecución manual pasa por la misma configuración segura, build SHA/digest, deploy, espera de revisión, asignación de tráfico y smoke test que el evento push. No añadir condiciones por evento que omitan gates ni una ruta manual que aplique migraciones o publique secretos.

**Criterios de aceptación**:
- [ ] `workflow_dispatch` ejecuta todos los pasos y validaciones de T03-T05 con el commit seleccionado.
- [ ] Los gates no se omiten mediante `if`, inputs opcionales o caminos alternos del evento manual.
- [ ] La ejecución manual también falla ante configuración ausente, revisión no operativa o smoke test fallido.
- [ ] La ruta manual no ejecuta migraciones ni requiere HMAC/OTP/SMTP.
- [ ] Una ejecución manual de prueba deja evidencia de la revisión, tráfico y smoke test sin revelar secretos.

**Contexto a leer**: `.github/context/architecture.md`; `.github/context/coding-standards.md`; `.github/copilot-instructions.md`; spec HU-01.4; `.github/workflows/deploy-aca.yml`.

**Nota técnica no bloqueante**: la spec exige paridad de validaciones para `workflow_dispatch`, pero no restringe qué rama puede seleccionarse manualmente. Esta descomposición aplica los mismos gates al commit seleccionado y no introduce una restricción de rama no aprobada.