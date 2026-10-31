# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: HU-01.1; HU-00.5; RF17 (capacidad futura diferida); RNF03; README; decisiones del PO del 2026-10-24 y 2026-10-30; `.github/workflows/deploy-aca.yml`
- **Fecha**: 2026-10-30
- **Estado**: Aprobada para implementación por el PO (2026-10-30)

---

## HU-01.4 — Configuración segura del entorno de producción

### Descripción

> Como responsable de despliegue de Mycroft, quiero que cada push a `master` publique y valide la revisión nueva de Mycroft en Azure Container Apps, para que la URL pública sirva la Home de la SPA y no una página antigua o WeatherForecast.

### Precondiciones

- [ ] La Container App `ca-mycroft-prod` y el workflow de despliegue a partir de `master` están disponibles.
- [ ] La imagen de producción contiene la Home pública de HU-01.1.
- [ ] Azure Container Apps, Azure Container Registry y GitHub Actions OIDC están configurados.
- [ ] La aplicación recibe configuración JWT válida y la cadena de conexión de producción mediante configuración segura.
- [ ] No se requiere dominio propio, SMTP, proveedor de email ni configuración de OTP.

### Flujo Principal

1. El responsable provisiona como GitHub Actions Secrets la clave privada activa para firmar JWT y la cadena de conexión de producción; los parámetros no secretos de JWT se configuran fuera de los archivos versionados.
2. Un push a `master` inicia el workflow y genera una imagen etiquetada con el commit desplegado.
3. El workflow publica esa imagen en Azure Container Registry y la asigna a una nueva revisión de Azure Container Apps mediante referencias seguras a los secretos requeridos.
4. El workflow espera a que la revisión correspondiente al commit quede aprovisionada, activa y reciba tráfico.
5. El workflow consulta la URL pública de la aplicación y comprueba que `GET /` responde con el `index.html` de la SPA y sus referencias al cliente.
6. El workflow falla si la revisión o la comprobación de contenido falla; solo concluye correctamente cuando confirma que la Home de HU-01.1 está sirviéndose y no se devuelve WeatherForecast ni contenido antiguo.
7. Los logs del workflow no revelan secretos.

### Flujos Alternativos

**FA-1: Despliegue manual**
1. El responsable inicia el workflow mediante `workflow_dispatch`.
2. El workflow ejecuta las mismas comprobaciones de revisión, tráfico, secretos y contenido raíz que el despliegue por push a `master`.

### Flujos de Error

**FE-1: Configuración sensible ausente o inválida**
1. Falta un valor requerido o no satisface las validaciones de JWT o de conexión a base de datos.
2. La aplicación no se considera correctamente desplegada; el workflow informa el fallo sin mostrar valores secretos.

**FE-2: No inicia la nueva revisión**
1. La revisión nueva no llega a iniciar, no recibe tráfico o no sirve el contenido esperado.
2. El workflow identifica el commit/revisión que falló sin revelar secretos y termina con estado fallido.
3. No se exige que la revisión anterior conserve el tráfico; se acepta una interrupción temporal si no hay una revisión disponible.

### Criterios de Aceptación

- [ ] CA-1: La revisión desplegada recibe la configuración JWT requerida por HU-00.5 mediante configuración segura de runtime, sin exponer sus valores.
- [ ] CA-2: La cadena de conexión de producción se provisiona como secreto y no se incorpora a la imagen ni a archivos versionados.
- [ ] CA-3: El contenedor recibe la configuración sensible necesaria mediante referencias seguras de runtime; los valores no se incorporan a la imagen ni se muestran en logs.
- [ ] CA-4: Ningún valor secreto aparece en logs de GitHub Actions, en la salida del workflow ni en archivos versionados.
- [ ] CA-5: La imagen desplegada usa una etiqueta inmutable asociada al commit y el workflow identifica la nueva revisión creada para ese commit.
- [ ] CA-6: El workflow espera a que esa revisión esté aprovisionada, en ejecución y asignada al tráfico antes de validar la URL pública.
- [ ] CA-7: La comprobación HTTP de la URL pública valida que `GET /` responde HTTP 200 y sirve el punto de montaje y el bundle cliente de la SPA.
- [ ] CA-8: La comprobación falla si la raíz devuelve WeatherForecast, HTML/bundle de una versión anterior, un documento no perteneciente a la SPA o una respuesta HTTP no exitosa.
- [ ] CA-9: El workflow solo concluye correctamente cuando la revisión del commit desplegado recibe tráfico y supera el smoke test de `/`; un build y push de imagen exitosos no bastan.
- [ ] CA-10: Si falta configuración, la revisión no inicia/no recibe tráfico o falla el smoke test, el workflow termina con estado fallido y sin revelar secretos. Se acepta una interrupción temporal; no se exige conservar tráfico en la revisión anterior.
- [ ] CA-11: `workflow_dispatch` ejecuta las mismas validaciones que el despliegue automático por push a `master`.
- [ ] CA-12: El despliegue no configura OTP ni SMTP; ningún proveedor de email es requisito para que la revisión inicie.
- [ ] CA-13: El workflow de despliegue no ejecuta ni aplica migraciones de base de datos.

### Mockups / Referencias Visuales

> No aplica. El resultado funcional se valida en la URL de producción.

### Dependencias

- **Depende de**: HU-01.1 para la Home pública; HU-00.5 para la configuración JWT; configuración existente de Azure Container Apps, Azure Container Registry y GitHub Actions OIDC.
- **Bloqueada por**: Ninguna decisión funcional pendiente.
- **Relacionada con**: HU-00.5, que valida JWT sin dependencia de SMTP u OTP.

### Notas del PO

> Decisión del PO del 2026-10-24: no se dispone de dominio propio ni proveedor de correo; SMTP, envío de correo, OTP y verificación de email no forman parte del MVP. RF17 se conserva como capacidad futura diferida. Para producción siguen siendo necesarios JWT y la cadena de conexión, que se configuran como secretos. La clave privada JWT de producción se guarda como GitHub Actions Secret, no como Actions Variable; la clave local de User Secrets no se reutiliza. Si la revisión nueva falla, se acepta una interrupción temporal en vez de exigir conservar el tráfico anterior. Los valores secretos no deben compartirse por chat.
>
> Aprobación explícita del PO para implementación y confirmación del 2026-10-30: el workflow de despliegue no ejecuta ni aplica migraciones. La publicación a `master` debe comprobar que la revisión del commit está activa y recibe tráfico, y superar el smoke test de la SPA en `/`.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-01.4 | Comportamiento del tráfico ante fallo de una revisión nueva. | ✅ Resuelta por el PO: se acepta interrupción temporal. |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-01.4 | El workflow actual no contiene pasos para esperar/verificar que la revisión del commit esté activa ni para validar `GET /`. Decomposer/Clarifier debe definir e implementar esas comprobaciones, incluido cómo detectar WeatherForecast o contenido obsoleto. | 🛠️ Decomposer/Clarifier |
| 2 | HU-01.4 | Definir la configuración JWT segura de runtime necesaria para HU-00.5 y sus referencias a secretos. El algoritmo, tamaño de clave y nombres exactos de parámetros no quedan prescritos por esta spec. | 🛠️ Decomposer/Clarifier |
| 3 | HU-01.4 | El workflow actual aplica migraciones mediante `dotnet ef database update`, en contradicción con el criterio aprobado; debe retirarse esa ejecución del despliegue. | 🛠️ Decomposer/Clarifier |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|---|---|---|
No quedan preguntas funcionales pendientes para esta HU. Los detalles técnicos abiertos están clasificados para Decomposer/Clarifier.