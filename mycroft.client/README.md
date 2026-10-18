# React + TypeScript + Vite

Cliente web de Mycroft, una SPA construida con React, TypeScript y Vite. En su estado actual ofrece el flujo de acceso con segundo factor por correo electrónico.

## Stack

- React 19 y TypeScript 6
- Vite 8
- Vitest y Testing Library para pruebas de interfaz y hooks
- Oxlint para análisis estático

## Funcionalidad disponible

La pantalla de acceso permite:

1. Enviar correo y contraseña a la API.
2. Introducir el código OTP de seis dígitos recibido por correo.
3. Solicitar el reenvío del código, respetando el intervalo de espera de 60 segundos.
4. Completar la autenticación y conservar el access token únicamente en memoria durante la sesión de la página.

La interfaz no persiste el token en almacenamiento web. El cliente implementa estas operaciones de identidad:

| Método | Ruta | Propósito |
| --- | --- | --- |
| `POST` | `/api/v1/identity/login` | Validar credenciales e iniciar el desafío OTP |
| `POST` | `/api/v1/identity/otp/verify` | Verificar el código y recibir el access token |
| `POST` | `/api/v1/identity/otp/resend` | Solicitar un nuevo código para el desafío actual |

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
