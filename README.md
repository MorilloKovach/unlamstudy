# UNLaM Study

Plataforma de estudio para estudiantes de **Ingeniería en Informática de la UNLaM**.
Incluye materias, apuntes colaborativos en Markdown, parciales jugables, guías de estudio y
moderación de contenido.

> UNLaM Study es un proyecto independiente desarrollado por estudiantes para la comunidad de
> Ingeniería Informática de la UNLaM. **No es un sistema oficial ni está avalado formalmente por la
> universidad.**

## Stack

- **Backend:** .NET 10, ASP.NET Core, PostgreSQL + EF Core, BCrypt, JWT en cookie `HttpOnly`.
- **Frontend:** React 19 + TypeScript + Vite + Tailwind CSS v4.
- **Autenticación:** código OTP de 6 dígitos enviado al correo `@alumno.unlam.edu.ar` al registrarse y luego aproximadamente cada 30 días (configurable).
- **Despliegue:** API en Render (Docker) y frontend en Vercel.

## Inicio rápido

### Backend

```bash
cd backend
dotnet tool restore
dotnet ef database update --project UnlamStudy.Infrastructure --startup-project UnlamStudy.Infrastructure
dotnet run --project UnlamStudy.Api
```

Antes de arrancar, configurá los secretos locales. Las claves de JWT y OTP se guardan con
**Secret Manager de .NET**, fuera del repositorio:

```powershell
cd backend
dotnet user-secrets set "Jwt:Key" "<clave-aleatoria-de-32-o-mas-caracteres>" --project UnlamStudy.Api
dotnet user-secrets set "Otp:HmacKey" "<otra-clave-aleatoria>" --project UnlamStudy.Api
```

La cadena de conexión local puede ir en `backend/UnlamStudy.Api/appsettings.Local.json`
(ignorado por Git y excluido del publish) o en la variable de entorno
`ConnectionStrings__DefaultConnection`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=unlamstudy;Username=postgres;Password=TU_PASSWORD_LOCAL"
  }
}
```

Para generar claves aleatorias en PowerShell:

```powershell
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 48
$rng.GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

La API queda en `http://localhost:5074` y Swagger en `http://localhost:5074/swagger`.
En desarrollo el código OTP se imprime en la consola (no se envía correo real).

No incluyas `appsettings.Local.json` ni secretos en el repositorio o en una exportación limpia.

### Frontend

```bash
cd frontend
cp .env.example .env
npm install
npm run dev
```

El frontend queda en `http://localhost:5173`.

## Documentación

- [Guía de deploy Render + Vercel](DEPLOY.md)
- [Backend: configuración, endpoints y despliegue en Render](backend/README.md)
- [Frontend: autenticación y despliegue en Vercel](frontend/README.md)
- [Roadmap](ROADMAP.md)

## Flujo de autenticación

1. El alumno se registra con un email `@alumno.unlam.edu.ar`.
2. La API envía un código de 6 dígitos al correo institucional.
3. Al verificar el código se crea la cuenta y se setea la cookie `unlam_session`.
4. El código se vuelve a pedir cuando pasó un mes desde la última verificación; dentro de esa
   ventana el login abre la sesión solo con email y contraseña.
5. Las peticiones mutables requieren `X-CSRF-Token`.

El JWT **no** se guarda en `localStorage`: viaja en una cookie `HttpOnly`, y el frontend solo
recibe los datos públicos del usuario y el token CSRF.

## Materias en curso y aprobadas

- El dashboard prioriza **"Mis materias"** (las que se están cursando) y muestra debajo una sección
  aparte de **"Materias aprobadas"**. Una materia aprobada no se mezcla con las materias en curso.
- Cualquier materia del plan puede marcarse como aprobada desde el menú de su tarjeta, aunque nunca
  se haya agregado a "Mis materias" (por ejemplo, materias de años anteriores).
- La nota final es opcional y, si se carga, debe ser un entero de 4 a 10. Las materias aprobadas sin
  nota cuentan como aprobadas pero no entran en el promedio.
- Quitar la aprobación deja la materia libre: no vuelve automáticamente a "Mis materias".
- El perfil muestra el promedio, la cantidad y el listado de materias aprobadas, y permite editar la
  nota sin desaprobar la materia.

## Apuntes colaborativos

- Cada unidad muestra sus apuntes aprobados directamente en la página de la materia, renderizados
  desde Markdown (encabezados, listas, tablas, código y fórmulas con KaTeX).
- Cualquier alumno autenticado puede escribir un apunte; queda `Pending` y suma **+10 de
  reputación** al aprobarse.
- Sobre un apunte publicado se puede **proponer una edición** con el editor precargado. La
  propuesta también queda `Pending` y suma **+5** al aprobarse; el apunte no cambia hasta que un
  moderador la acepta.
- La moderación compara la versión publicada con la propuesta, muestra autor y resumen del cambio,
  y permite aprobar o rechazar con un motivo.
- Límites: título 5–150 caracteres, contenido 50–30.000, resumen 300; 5 aportes cada 15 minutos y
  20 cada 24 horas.
- Seguridad: solo Markdown (se rechaza HTML y esquemas peligrosos), render sin HTML crudo, enlaces
  solo `http/https`, autorización por roles, CSRF, una propuesta pendiente por usuario y apunte,
  bloqueo de autoaprobación y control de versión para evitar pisadas entre aprobaciones.

## Seguridad

- No commitear secretos ni `appsettings.Local.json`.
- En producción configurar `Jwt__Key`, `Otp__HmacKey`, `ConnectionStrings__DefaultConnection`,
  credenciales SMTP y `Cors__AllowedOrigins` con el dominio exacto de Vercel.
- Para el repositorio nuevo, exportá el árbol de trabajo sin `.git`, `appsettings.Local.json`
  ni `.env`; así el historial arranca limpio y no arrastra secretos.
- Rotar cualquier secreto que se haya usado en el proyecto anterior, aunque ya no esté en el código.
- Usar HTTPS y, si el frontend y la API están en dominios distintos, revisar la sección de
  cookies de terceros en `frontend/README.md`.
