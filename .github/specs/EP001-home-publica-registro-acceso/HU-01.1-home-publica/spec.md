# Especificación Funcional

## Metadata

- **Épica**: EP001 — Home pública, registro y acceso
- **Fuente**: RF02; RF01 (rutas de acceso); RNF03; aclaraciones del PO del 2026-10-23
- **Fecha**: 2026-10-23
- **Estado**: Aprobada

---

## HU-01.1 — Home pública de Mycroft

### Descripción

> Como visitante de Mycroft, quiero conocer brevemente el producto y acceder al registro o al inicio de sesión, para decidir cómo comenzar a usar la plataforma.

### Precondiciones

- [ ] La aplicación web está disponible.
- [ ] Existen las rutas públicas `/register` y `/login` definidas por esta épica.
- [ ] El contenido público se presenta en español.

### Flujo Principal

1. Un visitante sin sesión accede a `/`.
2. Al iniciar la aplicación en desarrollo, el navegador abre la ruta raíz `/` y el sistema muestra la Home pública de Mycroft, sus capacidades principales y una sección breve de seguridad.
3. El visitante selecciona la acción para registrarse y navega a `/register`, o selecciona iniciar sesión y navega a `/login`.
4. El diseño conserva la dirección visual de la interfaz actual de acceso de Mycroft.

### Flujos Alternativos

**FA-1: Visitante con sesión autenticada**
1. Una persona con sesión autenticada navega a `/`.
2. El sistema la redirige a `/dashboard`.

**FA-2: Llegada al dashboard antes de implementar RF02**
1. La persona autenticada llega a `/dashboard` mientras el dashboard operativo de RF02 aún no está disponible.
2. El sistema muestra el estado privado provisional de sesión definido en HU-01.3; no presenta datos operativos ni simula el grid de RF02.

### Flujos de Error

**FE-1: Ruta de acción no disponible**
1. Si una ruta pública de registro o acceso no puede cargarse, el sistema informa que la acción no está disponible y no simula un registro o login satisfactorio.

### Criterios de Aceptación

- [ ] CA-1: `/` presenta una página pública accesible sin autenticación.
- [ ] CA-2: La página está en español e incluye presentación breve de Mycroft, un resumen de capacidades y una sección de seguridad; el contenido no afirma que funciones aún no entregadas estén disponibles.
- [ ] CA-3: La página ofrece acciones visibles para registro e inicio de sesión, que navegan respectivamente a `/register` y `/login`.
- [ ] CA-4: La página no incluye enlaces legales o de contacto hasta que el PO proporcione contenido o destinos aprobados.
- [ ] CA-5: La interfaz es utilizable en viewport móvil y escritorio y usa una dirección visual moderna, amigable y ligera: azul Azure con neutros y acentos pastel, manteniendo consistencia con la marca Mycroft sin replicar otras interfaces.
- [ ] CA-6: Una sesión autenticada que accede a `/` se redirige a `/dashboard`.
- [ ] CA-7: Mientras RF02 esté pendiente, `/dashboard` está protegido y muestra únicamente el estado provisional de sesión descrito en HU-01.3; no implementa grid, KPIs ni creación de tareas de RF02/RF03.
- [ ] CA-8: Al iniciar la aplicación con el perfil de desarrollo, el navegador abre `/` y presenta la Home pública para navegar; la respuesta del endpoint de ejemplo WeatherForecast no se utiliza como página de entrada.
- [ ] CA-9: La Home ocupa como mínimo el alto completo del viewport y permite desplazamiento vertical cuando su contenido excede ese alto; no descuenta espacio arbitrario del viewport.
- [ ] CA-10: Los enlaces de inicio de sesión y registro abren sus rutas en una pestaña nueva, conservando la Home abierta en la pestaña original.

### Mockups / Referencias Visuales

> No se proporcionan mockups. El PO solicita una identidad visual moderna y amigable, con azul Azure y neutros; usar una tipografía sans serif de sistema con jerarquía clara, inspirada en la legibilidad de Notion sin copiar su interfaz. Mantener una marca M consistente entre header y footer; centrar los CTA del hero, el bloque de capacidades y el contenido de seguridad; omitir el pie «UN MISMO HILO DE TRABAJO», el rótulo, sello e inicio de sesión de la sección de seguridad, y el acento amarillo del logo. El footer incluye el año vigente y la marca; los enlaces legales quedan pendientes de destinos aprobados. El contenido será breve y en español.

### Dependencias

- **Depende de**: Ninguna.
- **Contrato compartido**: expone enlaces a `/register` y `/login`; HU-01.2 y HU-01.3 implementan esas rutas.
- **Bloqueada por**: Ninguna decisión funcional pendiente.
- **Relacionada con**: RF02. La Home de esta HU es pública y no es el dashboard operativo de RF02.

### Notas del PO

> La Home solicitada para EP001 es la página pública de entrada, no el dashboard autenticado. Debe presentar brevemente el producto, incluir capacidades y seguridad, y enlazar a registro/login. Se omite el footer legal/contacto mientras no existan contenidos o URLs aprobados. Se usan `/`, `/register`, `/login` y `/dashboard`.

> Dirección visual actualizada el 2026-10-24: azul Azure y tonos neutros/pastel; composición abierta, moderna y amigable, sin panel verde oscuro dominante ni réplica de Notion.

> Inicio de aplicación actualizado el 2026-10-24: el perfil de desarrollo abre la ruta raíz `/`, que presenta la Home pública como entrada de navegación.

> Actualización del PO del 2026-11-01: la Home pública debe ocupar todo el alto del viewport. Los enlaces de iniciar sesión y registrarse deben abrir una pestaña nueva para conservar la Home original.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|---|---|---|
| 1 | HU-01.1 | El dashboard operativo de RF02 no está implementado en EP001; se requiere un estado provisional protegido. | ✅ Resuelta por el PO |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|---|---|---|
| 1 | HU-01.1 | No hay mockup ni texto de marketing/legal aprobado. La spec limita el contenido a una presentación breve y omite enlaces legales/contacto. | 🟡 Menor |

## Preguntas para el PO

No quedan preguntas funcionales pendientes para esta HU.