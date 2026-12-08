# UNLaM Study - Frontend (Sprint 1)

Cliente web de **UNLaM Study** para estudiantes de Ingeniería en Informática.
Construido con **React 19 + TypeScript + Vite** y **Tailwind CSS v4**, con **React Router 7**.
Los apuntes se leen y editan en **Markdown** con render seguro y fórmulas **KaTeX**.

## Requisitos

- Node.js 20+
- La API del backend corriendo (por defecto en `http://localhost:5074`)

## Configuración

El frontend usa la variable de entorno `VITE_API_URL` (opcional):

- **Desarrollo local:** `http://localhost:5074` (valor por defecto si no se define).
- **Producción con proxy de Vercel:** dejar vacío o sin definir; las llamadas van a `/api/...` en el mismo origen.
- **Producción sin proxy:** `https://tu-api.onrender.com`, sin barra final.

En un build de producción (`vite build` en modo `production`) la URL debe ser absoluta, usar
`https://` y no apuntar a `localhost`, `127.0.0.1` ni `::1`. Si no cumple, el build falla para
evitar publicar el frontend apuntando a una API local.

```bash
cp .env.example .env
```

`.env`:

```
VITE_API_URL=http://localhost:5074
```

> El backend tiene CORS habilitado para `http://localhost:5173` y `http://localhost:3000`.
> En producción configurá `Cors__AllowedOrigins` con la URL exacta del frontend (también acepta
> varias URLs separadas por coma o los índices `Cors__AllowedOrigins__0`, `__1`, etc.).

## Ejecutar

```bash
npm install
npm run dev      # http://localhost:5173
```

Otros scripts:

```bash
npm run build    # tsc -b && vite build
npm run preview  # sirve el build de producción
npm run lint     # oxlint
npm run test     # Vitest (helpers de materias, notas y promedio)
```

## Estructura

```
src/
  api/            Cliente HTTP y módulos por recurso (auth, subjects, resources, exams, guides, moderation)
  auth/           Contexto de autenticación, bootstrap de sesión y hook useAuth
  components/     Layout, guardas de ruta (ProtectedRoute / RoleRoute), Alert, PasswordInput,
                  markdown/, exam/, guide/
  lib/            Helpers de formato y etiquetas
  pages/          Login, Registro, Dashboard, Detalle de materia, Escribir apunte,
                  Proponer edición, Moderación, Importar examen, Rendir examen, Práctica,
                  Importar/editar guía, Guía de estudio
  types/          Tipos que reflejan los DTOs del backend
```

## Rutas

| Ruta | Acceso | Descripción |
| --- | --- | --- |
| `/` | Público | Redirige a `/dashboard` |
| `/login` | Público | Inicio de sesión |
| `/register` | Público | Registro (solo `@alumno.unlam.edu.ar`) |
| `/dashboard` | Público | Materias de todos los años; con sesión separa "Mis materias", aprobadas y catálogo |
| `/subjects/:subjectId` | Público | Unidades, apuntes aprobados, guías y exámenes de la materia |
| `/exams/:examId` | Público | Rendir un examen completo |
| `/guides/:guideId` | Público | Estudiar una guía (lectura + rondas por tema) |
| `/subjects/:subjectId/practice/:mode` | Público | Práctica (`quick` o `mixed`) |
| `/resources/new` | Autenticado | Escribir un apunte Markdown y enviarlo a revisión |
| `/notes/:noteId/propose` | Autenticado | Proponer una edición sobre un apunte aprobado |
| `/exams/import` | Autenticado | Importar un examen desde JSON |
| `/guides/import` | Autenticado | Importar una guía de estudio desde JSON |
| `/moderation` | Moderator / Admin | Aprobar o rechazar recursos, propuestas de apuntes, exámenes y guías |
| `/guides/:guideId/edit` | Moderator / Admin | Editar el JSON de una guía existente |

## Materias y notas finales

- Las tarjetas del dashboard permiten agregar la materia a "Mis materias", marcarla como aprobada
  con o sin nota, editar la nota y quitar la aprobación desde el menú de tres puntos.
- "Mis materias" tiene prioridad visual; las materias aprobadas se muestran en una sección aparte y
  nunca se mezclan con las que están en curso.
- La nota final es un entero opcional de 4 a 10. Una materia aprobada sin nota no suma al promedio.
- El perfil lista las materias aprobadas con su nota o el indicador "Sin nota" y permite editarla
  sin desaprobar la materia.

## Apuntes colaborativos

- **Lectura inline:** al desplegar una unidad de la materia se listan sus apuntes aprobados y el
  contenido Markdown se renderiza en el lugar (encabezados, listas, tablas, código y fórmulas).
- **Escribir:** el editor Markdown incluye barra de formato, vista previa y contador de caracteres.
  El apunte queda pendiente hasta que un moderador lo aprueba (+10 de reputación).
- **Proponer mejora:** el botón de cada apunte abre el editor precargado con el contenido actual y
  un resumen opcional del cambio. La propuesta queda pendiente (+5 al aprobarse) y no modifica el
  apunte publicado hasta ser aceptada.
- **Moderación:** la pestaña "Propuestas" muestra la versión publicada y la propuesta lado a lado,
  con autor, resumen, versión base y aviso si el apunte cambió. Permite aprobar o rechazar con un
  motivo.
- **Render seguro:** `MarkdownView` usa `react-markdown` con `remark-gfm`, `remark-math` y
  `rehype-katex`, sin `rehype-raw` y con `skipHtml`. Los enlaces solo se permiten si son
  `http/https` y las imágenes no se muestran.
- Los links de recursos heredados se siguen mostrando como enlaces externos.

## Exámenes y práctica

- **Rendir un examen:** reproductor con un widget por tipo de sección (opción múltiple, cloze,
  matching, ordenar palabras, diálogo y respuestas abiertas autoevaluadas). Al corregir se
  muestra el puntaje, el porcentaje y la **nota** con la escala del examen.
- **Práctica rápida:** toma secciones al azar de un examen de la materia.
- **Práctica mixta:** combina secciones de hasta 3 exámenes de la materia.
- **Importar:** se pega el JSON del parcial, se elige la materia (por defecto *Inglés Nivel I*)
  y queda pendiente de aprobación por un moderador.

## Guías de estudio

- **Estudiar una guía:** recorrido tema por tema: lectura del resumen → ronda de Verdadero/Falso →
  ronda de Multiple Choice. Al responder se corrige al instante: si está mal, se muestra la
  respuesta correcta y la explicación. El botón **Ver resumen** reabre la lectura del tema en
  cualquier momento.
- Al terminar todos los temas se muestra el puntaje total y por ronda, con opción de **repetir**.
- **Importar:** se pega el JSON (o se sube un archivo `.json`), se elige la materia (por defecto
  *Introducción a los Proyectos Informáticos*). Todas las guías quedan pendientes de revisión por
  otro moderador o administrador; nadie puede aprobar la propia.
- **Editar:** los moderadores pueden ajustar el JSON de una guía desde `/guides/:guideId/edit`
  (también desde el panel de la materia o el detalle de la guía).

## Autenticación

- El login es en **dos pasos** (email + contraseña → código de 6 dígitos enviado al correo
  institucional) **solo cuando pasó la ventana de verificación** (30 días por defecto). Dentro de
  esa ventana la API abre la sesión directamente con email y contraseña (200); si hace falta el
  código responde 202 con el desafío.
- La sesión vive en una cookie `HttpOnly` (`unlam_session`). **No se usa `localStorage` ni
  `sessionStorage`** para guardar el JWT.
- Al cargar la app, `AuthProvider` llama a `GET /api/auth/session` para restaurar la sesión.
- Las peticiones mutables (`POST`, `PUT`, `PATCH`, `DELETE`) envían `X-CSRF-Token` con el token
  devuelto por la API.
- `useAuth()` expone `user`, `isAuthenticated`, `isModerator`, `isLoading`, `startLogin`,
  `verifyLogin`, `startRegistration`, `verifyRegistration`, `resendOtp`, `logout` y
  `refreshProfile`.
- Las rutas protegidas esperan a que termine el bootstrap antes de redirigir a `/login`; las de
  moderación redirigen a `/dashboard`.
- Los campos de contraseña incluyen un botón para **mostrar/ocultar** el texto.
- El registro solo acepta emails `@alumno.unlam.edu.ar`.

## Despliegue en Vercel

La guía completa con las variables del backend está en [`../DEPLOY.md`](../DEPLOY.md).

1. Importar el repositorio y configurar **Root Directory** en `frontend`.
2. Framework Preset: **Vite**. Build Command: `npm run build`; Output Directory: `dist`.
3. Variable de entorno de Production `VITE_API_URL`:
   - `https://tu-api.onrender.com` si el navegador llama directo a Render.
   - Vacía o sin definir si usás el proxy de Vercel (recomendado para evitar bloqueo de cookies de terceros).
   - La variable se aplica en el próximo build; cambiar solo el panel de Vercel no modifica un deploy ya publicado.
4. `vercel.json` ya incluye el fallback de SPA para que funcionen rutas como `/dashboard`.
5. En Render, `Cors__AllowedOrigins` debe incluir el dominio exacto de Vercel (sin barra final).
6. Verificar el build localmente con `npm run build` antes de publicar. Un build de producción con
   `VITE_API_URL=http://localhost:5074` falla a propósito.

### Proxy opcional (recomendado para Safari/iOS)

Si el frontend y la API están en dominios distintos, la cookie es de terceros y Safari puede
bloquearla. Para que quede en el mismo origen, agregá un rewrite en `vercel.json`:

```json
{
  "rewrites": [
    {
      "source": "/api/:path*",
      "destination": "https://tu-api.onrender.com/api/:path*"
    },
    {
      "source": "/(.*)",
      "destination": "/index.html"
    }
  ]
}
```

Con ese rewrite dejá `VITE_API_URL` vacío. La API sigue necesitando
`Cors__AllowedOrigins` apuntando a la URL de Vercel porque el proxy reenvía el origen.
