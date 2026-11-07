# Especificación Funcional

## Metadata

- **Épica**: EP002 — Dashboard privado y navegación funcional
- **Fuente**: Solicitud del PO y aclaraciones del 2026-11-07
- **Fecha**: 2026-11-07
- **Estado**: Validada por el PO (2026-11-07)

---

## HU-02.8 — Ajustes del menú de usuario y filtro por persona asignada

### Descripción

> Como usuario autenticado, quiero identificar mi cuenta por mi nombre completo, mantener el menú de usuario en su posición al abrirlo y filtrar tareas eligiendo personas por nombre, para usar la navegación y la asignación sin tener que interpretar o escribir GUIDs.

### Precondiciones

- [ ] El usuario tiene una sesión autenticada y accede al shell privado.
- [ ] El perfil propio expone el nombre completo del usuario, según HU-02.4.
- [ ] Las personas disponibles para asignación pertenecen a la organización autenticada.

### Flujo Principal

1. La aplicación obtiene el perfil propio del usuario autenticado y muestra su `FullName` en el botón del menú.
2. El usuario abre el menú; el panel aparece debajo del botón sin desplazarlo ni cambiar la disposición del contenido.
3. En Tareas, el usuario escribe parte del nombre de una persona asignada.
4. Cuando hay texto de búsqueda, la aplicación muestra coincidencias de `FullName` de personas de la organización autenticada, paginadas de 20 en 20.
5. El usuario selecciona una persona y aplica el filtro de tareas correspondiente.

### Flujos Alternativos

**FA-1: Perfil propio aún no disponible o lectura fallida**
1. Mientras se obtiene el perfil o si no se puede leer, el botón muestra «Usuario».
2. Cuando el perfil está disponible, el botón muestra el `FullName` recibido.

**FA-2: Sin coincidencias en el directorio**
1. El usuario escribe un nombre que no coincide con ninguna persona disponible.
2. El selector no ofrece personas para seleccionar y no aplica un filtro por una persona distinta.

**FA-3: Retirar la selección de persona**
1. El usuario limpia la persona seleccionada.
2. El filtro explícito por persona se retira y se conservan las reglas de filtrado predeterminadas de HU-02.3.

**FA-4: La persona seleccionada ya no está disponible**
1. Se restaura desde la URL un `assigneeId` que no se puede resolver en el directorio de la organización autenticada.
2. El selector conserva el filtro y muestra «Persona no disponible» como etiqueta de la selección.
3. El usuario puede limpiar la selección para retirar el filtro.

La consulta puntual por el `assigneeId` existente para restaurar la selección no requiere texto de búsqueda; la espera de texto se aplica a la búsqueda por nombre.

### Flujos de Error

**FE-1: Error al consultar el directorio**
1. La búsqueda de personas falla.
2. La interfaz comunica que no pudo obtener resultados y permite reintentar; no aplica un filtro nuevo.

### Criterios de Aceptación

- [ ] CA-1: El botón del menú muestra el `FullName` recibido del perfil propio definido en HU-02.4; mientras el perfil carga o si la lectura falla, muestra «Usuario».
- [ ] CA-2: Al desplegarse, el panel aparece bajo el botón y no provoca que el botón, la navegación ni el contenido cambien de posición por un cambio en el flujo del layout.
- [ ] CA-3: El menú conserva el acceso a Perfil y Cerrar sesión, así como su comportamiento accesible de teclado definido en HU-02.1.
- [ ] CA-4: El filtro de persona asignada espera a que el usuario introduzca texto no vacío antes de consultar; busca por cualquier parte de `FullName` sin distinguir mayúsculas/minúsculas y permite elegir una sola persona, sin requerir que se introduzca o interprete un GUID.
- [ ] CA-5: Los resultados del selector se limitan a usuarios de la `OrganizationId` autenticada y exponen únicamente el identificador necesario para la selección y `FullName`; no se exponen datos personales sensibles.
- [ ] CA-6: Al seleccionar una persona y aplicar el filtro, las tareas se filtran por esa persona asignada. La interfaz resuelve la selección al identificador correspondiente y conserva el comportamiento del contrato de tareas establecido en HU-02.3.
- [ ] CA-7: Si no hay coincidencias, no se puede aplicar una selección inexistente; si falla la consulta del directorio, se informa el error y se permite reintentar sin aplicar un filtro nuevo.
- [ ] CA-8: Al retirar la selección, se elimina el filtro explícito por persona y se mantienen las reglas predeterminadas de HU-02.3.
- [ ] CA-9: Si el `assigneeId` de la URL no se puede resolver mediante una consulta puntual por ID en el directorio de la organización autenticada, el filtro se conserva y se muestra «Persona no disponible»; el usuario puede limpiar la selección. Esta consulta puntual no requiere texto de búsqueda.
- [ ] CA-10: Los resultados del directorio se presentan en páginas de 20 personas; el usuario puede navegar las páginas disponibles sin perder el texto de búsqueda.

### Mockups / Referencias Visuales

> No se proporcionan mockups. Conservar la dirección visual existente y el patrón de menú del shell privado.

### Dependencias

- **Depende de**: HU-02.1 para el shell y el menú; HU-02.3 para el grid de tareas y sus filtros; HU-02.4 para la consulta del perfil propio y `FullName`; RF12 para el directorio privado de usuarios.
- **Bloqueada por**: No hay bloqueos funcionales pendientes tras las aclaraciones del PO del 2026-11-07.

### Notas del PO

> Aclaración del 2026-11-07: el botón debe mostrar `FullName`; mientras el perfil no esté disponible o falle su lectura, debe conservar el texto «Usuario».
>
> Aclaración del 2026-11-07: al abrirse, el menú debe ser un panel superpuesto bajo el botón y no mover el botón ni el contenido.
>
> Aclaración del 2026-11-07: el filtro debe ser un selector/buscador de personas del directorio privado de la organización autenticada. Busca por coincidencia parcial de `FullName` sin distinguir mayúsculas/minúsculas. Al seleccionar a una persona, el filtro de tareas se aplica usando su identificador.
>
> Aclaraciones del PO del 2026-11-07: no se consulta el directorio hasta que el usuario introduce texto; los resultados se paginan de 20 en 20. Si un `assigneeId` restaurado desde la URL ya no está disponible en el directorio de la organización, se conserva el filtro y se muestra «Persona no disponible»; el usuario puede limpiar la selección.
>
> Aclaración del PO del 2026-11-07: la espera de texto aplica a la búsqueda por nombre. Se permite una consulta puntual por ID sin texto cuando se restaura un `assigneeId` existente en la URL.
>
> Esta decisión sustituye para la experiencia de usuario la decisión de HU-02.3 (2026-11-07) de introducir manualmente un GUID y no añadir un directorio. El contrato de consulta de tareas existente sigue utilizando el identificador de la persona asignada. Los resultados del selector solo necesitan exponer identificador y nombre completo, conforme al principio de privacidad de RF12.

## Ambigüedades Detectadas

| # | HU | Descripción | Estado |
|---|-----|-------------|---|
| — | HU-02.8 | Las aclaraciones funcionales de nombre, fallback, posición del menú, búsqueda, ámbito del directorio, selección no disponible y paginación se resolvieron con el PO el 2026-11-07. | Resuelta |

## Gaps Detectados

| # | HU | Descripción | Impacto |
|---|-----|-------------|---------|
| 1 | HU-02.8 | El repositorio no contiene actualmente un endpoint de búsqueda del directorio; la descomposición debe incluir el contrato y su implementación respetando `OrganizationId` y la privacidad de RF12. | 🟡 Técnico; cubierto por tareas de esta HU |
| 2 | HU-02.8 | RF12 menciona también Email/Team y usa referencias antiguas a `CustomerId`; esta HU limita deliberadamente los resultados a identificador y `FullName`, usando la `OrganizationId` autenticada según la decisión del PO y el contexto vigente. | 🟡 Documental; no amplía el alcance de esta HU |

## Preguntas para el PO

| # | Pregunta | Respuesta | Fecha |
|---|----------|-----------|-------|
| 1 | ¿El selector debe esperar a que haya texto para buscar, o mostrar el directorio completo con la búsqueda vacía? ¿Debe existir un mínimo de caracteres? | Esperar a que el usuario empiece a escribir; no hay búsqueda por nombre con texto vacío. | 2026-11-07 |
| 2 | Si un `assigneeId` guardado en la URL ya no se puede resolver en el directorio, ¿se limpia el filtro, se conserva con una etiqueta no disponible o se informa al usuario? | Conservar el filtro y mostrar «Persona no disponible»; permitir limpiar la selección. | 2026-11-07 |
| 3 | ¿Se requiere paginación o un límite de resultados si las mediciones de rendimiento muestran que hace falta? | Sí: paginar en grupos de 20 resultados. | 2026-11-07 |
| 4 | ¿Se permite resolver por ID la selección inicial de una URL sin texto de búsqueda? | Sí; es una consulta puntual para restaurar la selección y no inicia una búsqueda por nombre. | 2026-11-07 |
