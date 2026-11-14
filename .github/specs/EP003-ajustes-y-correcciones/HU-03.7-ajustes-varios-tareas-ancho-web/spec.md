# Especificación Funcional

## Metadata

- **Épica**: EP003 — Ajustes y correcciones
- **Fuente**: Solicitud del PO y referencias visuales compartidas en esta conversación
- **Fecha**: 2026-11-14
- **Estado**: Validada por el PO (2026-11-14)

---

## HU-03.7 — Ajustes de tareas y ancho de páginas

### Descripción

> Como persona usuaria de Mycroft, quiero identificar claramente la gestión de tareas y sus acciones, y disponer de un ancho de página consistente, para consultar y gestionar tareas con mayor claridad.

### Precondiciones

- [ ] La navegación con el desplegable de Tareas está disponible.
- [ ] El formulario de creación y el listado de tareas están disponibles.
- [ ] Las páginas incluidas en el ajuste de ancho están disponibles.

### Flujo Principal

1. La persona usuaria despliega el menú asociado a Tareas y encuentra «Gestión de Tareas» en lugar de la opción «Tareas» dentro del panel.
2. Al crear una tarea, cada campo obligatorio se identifica con un asterisco (`*`).
3. En el listado de tareas, la tabla muestra la fecha de creación de cada tarea.
4. En la columna «Acciones», la persona usuaria encuentra controles para editar o eliminar la tarea y acceder a su historial.
5. La Home pública y las páginas distintas de `/login` y `/register` usan el 100% del ancho del viewport hasta 1366 px inclusive, también en móvil, y el 80% por encima de 1366 px.

### Flujos Alternativos

**FA-1: Acceder al historial de una tarea**
1. La persona usuaria selecciona el control de historial de una fila.
2. La aplicación abre el historial de la tarea de esa fila, conservando el comportamiento y los permisos existentes.

**FA-2: Editar una tarea**
1. La persona usuaria selecciona el botón «Editar» de una fila.
2. La aplicación abre el modal para editar la tarea correspondiente.
3. En esta HU, el modal solo se abre; modificar y guardar la tarea queda fuera de alcance y se abordará en otra HU.

**FA-3: Eliminar una tarea**
1. La persona usuaria selecciona el botón «Eliminar» de una fila.
2. La aplicación elimina la tarea seleccionada conforme al comportamiento vigente de gestión de tareas y papelera.

### Flujos de Error

- No se definen comportamientos de error nuevos para las acciones de edición o historial; se conserva el manejo existente.

### Criterios de Aceptación

- [ ] CA-1: Dentro del menú desplegable asociado a Tareas, la opción actualmente llamada «Tareas» pasa a llamarse «Gestión de Tareas». El rótulo del control que despliega el menú, las demás opciones, rutas, permisos y comportamiento funcional existentes se conservan.
- [ ] CA-2: Todo campo que sea obligatorio para crear una tarea muestra un asterisco (`*`) junto a su etiqueta. La marca no convierte campos opcionales en obligatorios ni cambia las reglas de validación actuales.
- [ ] CA-3: La columna «Acciones» del listado incluye tres controles: un botón minimalista con icono de lápiz y tooltip «Editar», un botón «Eliminar» y un control para abrir el historial.
- [ ] CA-4: El control de historial abre el historial de la tarea de la fila seleccionada y conserva las reglas de acceso existentes.
- [ ] CA-5: El botón «Editar» abre el modal asociado a la tarea de la fila seleccionada. En esta HU no se modifican ni guardan datos; la edición funcional se abordará en otra HU.
- [ ] CA-6: El botón «Eliminar» elimina la tarea de la fila seleccionada y conserva el comportamiento vigente de gestión de tareas y papelera.
- [ ] CA-7: La tabla del listado de tareas muestra el campo «Fecha de creación» para cada tarea en formato `dd/MM/yyyy`.
- [ ] CA-8: Cada tarea tiene una fecha de creación persistida, comparable con las fechas de actualización y eliminación vigentes, y disponible para el listado. La tabla la presenta en formato `dd/MM/yyyy`.
- [ ] CA-9: La Home pública y todas las páginas excepto `/login` y `/register` usan el 100% del ancho del viewport cuando este mide 1366 px o menos, incluidos dispositivos móviles; por encima de 1366 px usan el 80%.
- [ ] CA-10: `/login` y `/register` conservan su ancho, apariencia y comportamiento actuales.
- [ ] CA-11: Los cambios de presentación no alteran rutas, permisos, datos ni interacciones funcionales no descritos en esta HU.
- [ ] CA-12: Las vistas privadas de EP002 conservan la identidad visual vigente de la Home pública según `mycroft.client/src/features/publicHome/components/PublicHomePage.css` y `PublicHomePage.tsx`; esta directriz no modifica `/`, `/login` ni `/register` fuera del ajuste de ancho expresamente solicitado.

### Mockups / Referencias Visuales

> Las capturas adjuntas muestran el desplegable de Tareas, el formulario «Nueva tarea» y la tabla del listado. Sirven como referencia del estado actual y de los elementos mencionados.

### Dependencias

- **Depende de**: HU-02.1 para la navegación privada; HU-02.3 para la creación de tareas; HU-03.1 para el menú de Tareas y el acceso al historial; HU-03.6 para el historial de tareas; RF 05 para la papelera; RF 06 para auditoría; RF 08 para el listado de tareas.
- **Bloqueada por**: Aclaraciones funcionales indicadas en «Preguntas para el PO».

### Notas del PO

> El texto «Tareas» dentro del menú desplegable debe cambiarse a «Gestión de Tareas»; el rótulo del control superior no cambia. Todos los campos obligatorios al crear una tarea deben mostrar `*`. La columna «Acciones» debe ofrecer un botón minimalista con lápiz y tooltip «Editar», un botón «Eliminar» y un botón para ir al historial. «Editar» abre el modal asociado a la tarea, pero modificar y guardar cambios se abordará en otra HU. «Eliminar» elimina la tarea conforme al comportamiento vigente. Cada tarea debe tener una fecha de creación persistida, comparable con las fechas de actualización y eliminación; el listado la muestra en formato `dd/MM/yyyy`. La Home pública y el resto de páginas, excepto login y registro, deben ocupar el 100% del viewport hasta 1366 px inclusive, también en móviles, y el 80% por encima de ese ancho.
>
> Para las vistas privadas de EP002, incluidos los placeholders, se conserva la referencia normativa de identidad visual de Home pública indicada por el contexto local. La solicitud de ancho no autoriza cambios adicionales de rutas, permisos, datos o interacciones.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|--------|
| — | HU-03.7 | La composición y el comportamiento de las acciones se aclararon: Editar abre el modal sin guardar cambios en esta HU, Eliminar elimina la tarea e Historial abre su historial. | Sin ambigüedades pendientes |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-03.7 | No se enumera qué campos del formulario de creación son obligatorios; el criterio se refiere a los campos que ya sean obligatorios según las reglas vigentes. | 🟡 Debe verificarse contra las reglas de creación existentes para validar la cobertura. |
| 2 | HU-03.7 | El listado debe exponer una fecha de creación persistida, pero el modelo y contrato actuales revisados no incluyen ese dato. | 🟡 Requiere extender persistencia y el contrato de lectura; revisar si hace falta una migración. |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| — | — | No quedan preguntas pendientes tras las aclaraciones del PO del 2026-11-14: la fecha de creación debe persistirse como las fechas de actualización/eliminación, y esta HU abre el modal sin implementar el guardado de cambios. | 2026-11-14 |