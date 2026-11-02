# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: Requisitos confirmados por el PO el 2026-10-31; HU-01.1, HU-01.2 y HU-01.3
- **Fecha**: 2026-10-31
- **Estado**: Aprobada para implementación por el PO (2026-10-31)

---

## HU-01.5 — Diseño unificado de acceso y registro

### Descripción

> Como visitante de Mycroft, quiero que el registro y el inicio de sesión formen parte de la misma experiencia visual de la Home pública, para reconocer la continuidad de la marca mientras accedo o creo una cuenta.

### Precondiciones

- [ ] La Home pública de HU-01.1 está disponible en español e incluye header, hero, secciones de capacidades y seguridad, y footer.
- [ ] Las rutas públicas `/login` y `/register` están disponibles conforme a HU-01.2 y HU-01.3.
- [ ] Los formularios y flujos vigentes de registro y login están disponibles; esta HU no modifica sus campos, validaciones, contratos ni comportamiento.

### Flujo Principal

1. El visitante abre `/login` o `/register`.
2. El sistema presenta en la ruta elegida la experiencia completa de la Home pública de HU-01.1: header, hero, secciones de capacidades y seguridad, y footer.
3. En la columna derecha del hero, el sistema presenta el formulario correspondiente a la ruta. Este formulario sustituye el visual actual de Proyectos/Tareas/Tiempo.
4. El header y el CTA del hero ofrecen únicamente la navegación a la ruta opuesta: desde `/login` a `/register` y desde `/register` a `/login`; no ofrecen un CTA duplicado hacia la ruta actual.
5. El visitante puede completar el formulario de registro o login. El sistema conserva íntegramente los campos, validaciones, contrato/API, estados y resultados de éxito o error vigentes.
6. Si el registro finaliza correctamente, el comportamiento posterior sigue HU-01.8: el cliente usa el login existente y, si autentica, navega a `/dashboard`; un fallo ofrece `/login`.
7. Si el login finaliza correctamente, el sistema conserva su comportamiento autenticado vigente y navega a `/dashboard`.

### Flujos Alternativos

**FA-1: Navegación entre registro e inicio de sesión**
1. Desde `/login`, el visitante selecciona el enlace o CTA de registro y navega a `/register`.
2. Desde `/register`, el visitante selecciona el enlace o CTA de inicio de sesión y navega a `/login`.
3. En cada ruta se presenta el formulario correspondiente dentro de la Home completa.

**FA-2: Usuario autenticado accede a `/login`**
1. Un usuario con sesión autenticada abre `/login`.
2. Se conserva la navegación autenticada vigente de HU-01.3 hacia `/dashboard`.

### Flujos de Error

**FE-1: Validación o resultado de error del formulario**
1. El registro o login encuentra datos inválidos, credenciales no autorizadas u otro error definido por el flujo vigente.
2. El sistema conserva los mensajes, estados y comportamiento de error actuales; el cambio visual no altera el contrato ni presenta la operación como exitosa.

**FE-2: Fallo al completar un flujo**
1. Ocurre un fallo durante el registro o la autenticación.
2. El sistema conserva el comportamiento de error vigente y no cambia la ruta de resultado ni crea una sesión de forma distinta a lo definido por HU-01.2 y HU-01.3.

### Criterios de Aceptación

- [ ] CA-1: `/login` y `/register` muestran la experiencia completa de la Home pública de HU-01.1, incluyendo header, hero, secciones de capacidades y seguridad, y footer.
- [ ] CA-2: En ambas rutas, el formulario correspondiente ocupa la columna derecha del hero y sustituye el visual actual de Proyectos/Tareas/Tiempo.
- [ ] CA-3: En `/login`, tanto el header como el CTA del hero ofrecen la ruta `/register`; ninguno ofrece un CTA duplicado hacia `/login`.
- [ ] CA-4: En `/register`, tanto el header como el CTA del hero ofrecen la ruta `/login`; ninguno ofrece un CTA duplicado hacia `/register`.
- [ ] CA-5: La experiencia es usable en móvil y escritorio, manteniendo accesibles las secciones de Home y el formulario de la ruta.
- [ ] CA-6: Se permite ajustar el copy y la presentación UX, pero el contenido permanece en español, conserva la identidad Mycroft y no afirma capacidades no entregadas.
- [ ] CA-7: El formulario de `/login` conserva exactamente los campos y validaciones actuales: email y contraseña.
- [ ] CA-8: El formulario de `/register` conserva exactamente los campos y validaciones actuales: nombre completo con máximo de 88 caracteres, email y contraseña conforme a la política vigente de HU-01.2.
- [ ] CA-9: La presentación visual no modifica el contrato/API ni los estados de registro y login definidos por HU-01.2, HU-01.3 y HU-01.8.
- [ ] CA-10: Tras registro exitoso, se conserva la secuencia de HU-01.8; login normal mantiene la navegación autenticada a `/dashboard` definida por HU-01.3.
- [ ] CA-11: Tras un login exitoso, se conserva la navegación autenticada a `/dashboard`; los demás comportamientos de sesión siguen siendo los definidos en HU-01.3.

### Mockups / Referencias Visuales

> No se proporcionan mockups nuevos. La referencia visual es la Home pública definida en HU-01.1 y los formularios existentes de registro y login. En las rutas de autenticación, el formulario correspondiente se integra en la columna derecha del hero en lugar del visual actual de Proyectos/Tareas/Tiempo.

### Dependencias

- **Depende de**: HU-01.1 para la estructura, el contenido y la dirección visual de la Home pública; HU-01.2 para el formulario, validaciones y resultado del registro; HU-01.3 para el formulario, la autenticación y la navegación del login.
- **Bloqueada por**: Ninguna decisión funcional pendiente.
- **Relacionada con**: RF01. Esta HU unifica la presentación de las rutas de acceso sin ampliar ni modificar su funcionalidad.

### Notas del PO

> Requisitos confirmados el 2026-10-31: las rutas `/login` y `/register` conservan la Home pública completa de HU-01.1. El formulario se ubica en la columna derecha del hero y sustituye el visual actual de Proyectos/Tareas/Tiempo. En header y CTA del hero se ofrece solo la ruta opuesta, sin CTA duplicado hacia la ruta actual. La experiencia debe ser usable en móvil y escritorio.
>
> Se permite ajustar copy y presentación UX. Se preservan exactamente los campos, validaciones, API y estados. La decisión visual anterior de redirigir el registro a `/login` sin sesión quedó supersedida por HU-01.8, aprobada el 2026-11-02; el login conserva su navegación autenticada a `/dashboard`.

## Ambigüedades Detectadas

No se detectan ambigüedades funcionales pendientes.

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-01.5 | No se detectan ambigüedades funcionales pendientes. | No aplica |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-01.5 | Los detalles técnicos de composición responsive, puntos de quiebre y adaptación del hero/formulario a distintos viewports no están especificados; definirlos durante Decomposer/Clarifier sin cambiar el requisito funcional de usabilidad móvil y escritorio. | 🛠️ Decomposer/Clarifier |

## Preguntas para el PO

No quedan preguntas funcionales pendientes para esta HU.
