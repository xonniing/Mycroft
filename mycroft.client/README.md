# React + TypeScript + Vite

Cliente web de Mycroft, una SPA construida con React, TypeScript y Vite. El alcance aprobado para el MVP usa login con email y contraseña, sin verificación ni segundo factor por correo. La implementación actual todavía contiene el flujo OTP heredado y queda pendiente su alineación con las HU de identidad.

## Stack

- React 19 y TypeScript 6
- Vite 8
- Vitest y Testing Library para pruebas de interfaz y hooks
- Oxlint para análisis estático

## Funcionalidad disponible

El flujo objetivo de acceso permite:

1. Enviar email y contraseña a la API.
2. Recibir el access token tras autenticar correctamente una cuenta activa.
3. Conservar el access token únicamente en memoria durante la sesión de la página.

La interfaz no persiste el token en almacenamiento web. **La tabla refleja el contrato que debe tener el cliente al completar las HU; las rutas OTP todavía presentes en el código son heredadas y deben retirarse.**

| Método | Ruta | Propósito |
| --- | --- | --- |
| `POST` | `/api/v1/identity/login` | Validar credenciales y recibir el access token |

## Funcionalidad de la interfaz

| Ruta | Funcionalidad disponible |
| --- | --- |
| `/` | Home pública |
| `/login`, `/register` | Acceso y registro; el flujo conserva pendientes de alineación con el MVP documentado |
| `/dashboard` | Dashboard privado con tareas, indicadores y actividad |
| `/tasks` | Grid/listado, filtros, creación rápida, edición y estados Kanban |
| `/tasks/trash` | Papelera y recuperación de tareas |
| `/tasks/:taskId/history` | Historial de tareas |
| `/projects` | Gestión básica de proyectos, sujeta a permisos |
| `/calendar` | Calendario de tareas; el enlace de navegación se llama **Board** y permite consultar/reprogramar |
| `/time-tracking` | Grilla mensual, selección de día, imputaciones y ausencias en modales separados |
| `/profile` | Perfil propio |

En control horario, los días futuros del mes actual no muestran agregados. El formulario de imputación mantiene fecha y hora separadas y transmite los wall-times elegidos. El estado parcial/completo de cada requisito y las funciones pendientes están en el [índice RF/RNF del proyecto](../.github/docs/Index_Mycroft.md).

## Requisitos

- Node.js y npm
- API de Mycroft en ejecución para probar el flujo de autenticación completo

## Desarrollo local

Desde este directorio:

```bash
npm install
npm run dev
```

Vite inicia el cliente en el puerto `50906` de forma predeterminada. Las llamadas a `/api` se envían al backend. El destino se determina en este orden:

1. `ASPNETCORE_HTTPS_PORT`, como `https://localhost:<puerto>`.
2. El primer valor de `ASPNETCORE_URLS`.
3. `https://localhost:7276` si no se definió ninguno.

En desarrollo, Vite intenta configurar HTTPS usando los certificados de desarrollo de ASP.NET Core. Si no están disponibles, continúa sin forzar HTTPS.

## Validación

```bash
npm run build
npm run lint
npm run test
```

`build` ejecuta la comprobación TypeScript y genera el bundle de producción. `lint` ejecuta Oxlint y `test` ejecuta Vitest en modo no interactivo.

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## Despliegue publicado

La web está alojada en Azure Container Apps: [ca-mycroft-prod](https://ca-mycroft-prod.purplesmoke-87c569a4.francecentral.azurecontainerapps.io/). El alojamiento se mantiene en Azure con foco en contener costes. SQL Server permanece en pausa hasta la primera solicitud que necesita consultar la base de datos, que inicia su reanudación.

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the Oxlint configuration

If you are developing a production application, we recommend enabling type-aware lint rules by installing `oxlint-tsgolint` and editing `.oxlintrc.json`:

```json
{
  "$schema": "./node_modules/oxlint/configuration_schema.json",
  "plugins": ["react", "typescript", "oxc"],
  "options": {
    "typeAware": true
  },
  "rules": {
    "react/rules-of-hooks": "error",
    "react/only-export-components": ["warn", { "allowConstantExport": true }]
  }
}
```

See the [Oxlint rules documentation](https://oxc.rs/docs/guide/usage/linter/rules) for the full list of rules and categories.
