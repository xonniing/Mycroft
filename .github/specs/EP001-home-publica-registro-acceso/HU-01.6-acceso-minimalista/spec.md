# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: Nueva solicitud y confirmaciones del PO del 2026-10-31; HU-01.2, HU-01.3 y HU-01.5
- **Fecha**: 2026-10-31
- **Estado**: Aprobada para implementación por el PO (2026-10-31)

---

## HU-01.6 — Acceso y registro minimalistas

### Descripción

> Como visitante de Mycroft, quiero acceder o registrarme en pantallas propias, sencillas y minimalistas, para completar el flujo correspondiente sin que la Home pública interfiera.

### Alcance y relación con HU-01.5

Esta HU ajusta y reemplaza **únicamente los requisitos visuales de autenticación** de HU-01.5 para `/login` y `/register`. En esas rutas ya no se presenta la Home pública completa: se quitan su header, hero, secciones de capacidades y seguridad, y footer. Cada ruta presenta una pantalla propia para su flujo, con marca Mycroft, el formulario correspondiente y un enlace al otro flujo. Los campos de contraseña incluyen controles para mostrar u ocultar su contenido; esta interacción no cambia el contrato ni el comportamiento de autenticación.

La referencia visual indicada por el PO es Notion, solo como inspiración general de sencillez y minimalismo. No se copiarán su marca ni elementos de interfaz identificativos. Esta HU no reabre ni modifica el comportamiento funcional, los campos, las validaciones, el contrato/API, los estados de carga o error, la sesión ni los destinos aprobados en HU-01.2, HU-01.3 y HU-01.5.

### Precondiciones

- [ ] Las rutas públicas `/login` y `/register` están disponibles.
- [ ] Los flujos funcionales vigentes de login y registro de HU-01.2 y HU-01.3 están disponibles.
- [ ] La marca tipográfica y el símbolo M actuales de Mycroft están disponibles.

### Flujo Principal

1. El visitante abre `/login` o `/register`.
2. El sistema muestra en la ruta elegida únicamente una pantalla propia del flujo correspondiente, con marca Mycroft, formulario simple y enlace al otro flujo; no muestra la Home pública completa ni sus secciones de contenido.
3. En `/login`, el visitante introduce email y contraseña y envía el formulario.
4. Si las credenciales son válidas, el sistema conserva la sesión autenticada solo en memoria y navega a `/dashboard`.
5. En `/register`, el visitante introduce nombre completo, email y contraseña y envía el formulario.
6. Si el registro es válido y finaliza correctamente, se sigue HU-01.8: el cliente usa el login existente y, si autentica, establece sesión en memoria y navega a `/dashboard`; si falla, ofrece `/login`.
7. El visitante puede cambiar entre `/login` y `/register` mediante el enlace del flujo opuesto.

### Flujos Alternativos

**FA-1: Navegación entre login y registro**
1. Desde `/login`, el visitante sigue el enlace de registro y navega a `/register`.
2. Desde `/register`, el visitante sigue el enlace de login y navega a `/login`.
3. En cada ruta se presenta la pantalla propia del flujo de destino.

**FA-2: Usuario con sesión vigente abre `/login`**
1. Un usuario con sesión autenticada abre `/login`.
2. Se conserva la redirección vigente a `/dashboard`, conforme a HU-01.3.

**FA-3: Recarga de la aplicación**
1. El usuario recarga la SPA.
2. La sesión en memoria se pierde y se requiere iniciar sesión de nuevo, conforme a HU-01.3.

### Flujos de Error

**FE-1: Datos de formulario inválidos**
1. El usuario envía datos que no cumplen las validaciones vigentes del flujo elegido.
2. El sistema conserva los errores actuales y no presenta la operación como exitosa.

**FE-2: Credenciales de login no autorizadas**
1. El email no existe, la cuenta está eliminada o la contraseña es incorrecta.
2. Se conserva la respuesta y presentación genérica vigentes de HU-01.3 (`401 Unauthorized`, `Usuario no autorizado`); no se emite token ni se revela la existencia o estado de la cuenta.

**FE-3: Fallo al completar registro o autenticación**
1. Ocurre un fallo durante el registro o login.
2. El sistema conserva los estados de carga y error vigentes, no comunica un éxito falso y no modifica los resultados o destinos funcionales aprobados.

### Criterios de Aceptación

- [ ] CA-1: `/login` y `/register` presentan pantallas propias para sus flujos, no la Home completa de HU-01.1/HU-01.5.
- [ ] CA-2: Las rutas de autenticación no muestran el header, hero, secciones de capacidades o seguridad ni footer de la Home pública.
- [ ] CA-3: Cada pantalla presenta marca Mycroft, el formulario correspondiente y un enlace funcional al otro flujo.
- [ ] CA-4: Ambas pantallas comparten una composición sencilla sobre fondo blanco, con una columna compacta centrada, marca M/Mycroft, formulario y CTA azul; la referencia de Notion inspira solo el minimalismo y no se copian su marca ni su UI identificativa.
- [ ] CA-5: Las pantallas permiten completar el flujo en móvil y escritorio, conservando el requisito de usabilidad responsive de HU-01.5.
- [ ] CA-6: El login solicita únicamente email y contraseña y conserva el contrato, las validaciones y los estados de carga/error vigentes.
- [ ] CA-7: El registro solicita nombre completo (máximo 88 caracteres), email y contraseña conforme a la política vigente de HU-01.2; conserva el contrato y los estados de carga/error actuales.
- [ ] CA-8: Un login exitoso conserva la sesión únicamente en memoria y navega a `/dashboard`; no se altera el comportamiento de sesión vigente de HU-01.3.
- [ ] CA-9: El resultado de un registro exitoso sigue HU-01.8; el endpoint de registro no emite JWT y la sesión solo se establece tras login válido.
- [ ] CA-10: La presentación visual no modifica el contrato/API ni los resultados, validaciones o mensajes de error funcionales de HU-01.2, HU-01.3 y HU-01.8, excepto por el control local de mostrar/ocultar contraseña especificado en CA-12.
- [ ] CA-11: El alcance no añade login social o proveedores (incluidos Google o SSO), recuperación de contraseña, copy legal, términos u otras funciones o requisitos no solicitados.
- [ ] CA-12: Los tres campos de contraseña (login, contraseña de registro y confirmación de contraseña) comienzan ocultos y cada uno tiene un botón con icono que alterna su visibilidad de manera independiente. El control no envía ni almacena el contenido de forma distinta.

### Mockups / Referencias Visuales

> La referencia visual es la captura de inicio de sesión de Notion adjuntada por el PO en la conversación, usada solo como inspiración de una pantalla blanca, sencilla y centrada. El PO confirmó una columna compacta centrada, la marca M/Mycroft, los campos actuales, un CTA azul y un enlace al otro flujo. No se copian su marca, proveedores sociales ni UI identificativa.

### Dependencias

- **Depende de**: HU-01.2 para campos, política de contraseña y resultado del registro; HU-01.3 para login, sesión y navegación; HU-01.5 para la composición visual anterior que esta HU reemplaza en las rutas de autenticación.
- **Alcance de reemplazo**: Solo los requisitos visuales de autenticación de HU-01.5. Sus requisitos funcionales y los contratos aprobados en HU-01.2/HU-01.3 permanecen vigentes sin cambios.
- **Bloqueada por**: Aprobación del PO de esta especificación completa. No se documentan bloqueantes funcionales para preservar los flujos existentes.

### Notas del PO

> El PO confirmó que la Home completa de HU-01.5 no debe estar en `/login` ni `/register` y que desea páginas separadas, sencillas y minimalistas, inspiradas en la referencia visual de Notion sin copiar su marca/UI. Cada ruta debe mostrar solo su pantalla propia de acceso o registro, la marca Mycroft, un formulario simple y el enlace al otro flujo. Confirmó explícitamente que no quiere logins sociales ni proveedores (Google, SSO u otros).
>
> El 2026-10-31, el PO confirmó la dirección visual concreta: fondo blanco, columna compacta centrada, símbolo M y nombre Mycroft, textos y ayudas existentes, CTA azul y enlace al otro flujo. Login y registro compartirán esta composición.
>
> Se preserva el comportamiento funcional aprobado para los formularios y la presentación. La ruta anterior del registro a `/login` sin sesión quedó supersedida por HU-01.8, aprobada el 2026-11-02; el endpoint de registro sigue sin emitir JWT y la autenticación usa el endpoint de login existente. No se añaden copy legal, términos, recuperación de contraseña ni otros requisitos no solicitados.
>
> El PO aprobó la especificación completa para implementación el 2026-10-31. Se consultó `.github/docs/Index_Mycroft.md` porque `.github/specs/_index.md` no existe en el repositorio.
>
> El PO confirmó el 2026-10-31 que los campos de contraseña de login, registro y confirmación deben iniciar ocultos y disponer cada uno de un icono independiente para mostrar/ocultar el contenido.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-01.6 | La referencia, marca Mycroft y composición compartida se confirmaron por el PO el 2026-10-31. | ✅ Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-01.6 | La referencia visual se compartió como captura en la conversación y no está versionada en el repositorio. La dirección verificable quedó descrita en CA-4. | 🟡 Menor: conservar la descripción textual como criterio de revisión |
| 2 | HU-01.6 | El índice de backlog indicado por las instrucciones del repositorio, `.github/specs/_index.md`, no existe. Se consultó el índice disponible `.github/docs/Index_Mycroft.md`; su alcance es el índice de requisitos funcionales/no funcionales y estado del proyecto, no la estructura del backlog. | 🟡 Menor: advertencia documental; la HU y su épica se identifican con las especificaciones existentes |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|----------|-------|
| 1 | ¿El PO aprueba esta especificación completa de HU-01.6? | Sí, aprobada el 2026-10-31. | 2026-10-31 |