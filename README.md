# UNLaM Study

Plataforma de estudio para estudiantes de **Ingeniería en Informática de la UNLaM**.
Incluye materias, apuntes, parciales jugables, guías de estudio y moderación de contenido.

## Stack

- **Backend:** .NET 10, ASP.NET Core, PostgreSQL + EF Core, BCrypt, JWT en cookie `HttpOnly`.
- **Frontend:** React 19 + TypeScript + Vite + Tailwind CSS v4.
- **Autenticación:** código OTP de 6 dígitos enviado al correo `@alumno.unlam.edu.ar` en cada login.
- **Despliegue:** API en Render (Docker) y frontend en Vercel.

## Inicio rápido

### Backend

```bash
cd backend
dotnet tool restore
dotnet ef database update --project UnlamStudy.Infrastructure --startup-project UnlamStudy.Infrastructure
dotnet run --project UnlamStudy.Api
```

Antes de arrancar, completá tus credenciales locales (ver más abajo): los archivos versionados
solo contienen placeholders. La API queda en `http://localhost:5074` y Swagger en
`http://localhost:5074/swagger`. En desarrollo el código OTP se imprime en la consola
(no se envía correo real).

Las credenciales locales se pueden guardar en
`backend/UnlamStudy.Api/appsettings.Local.json` (ignorado por Git). Ese archivo se carga
solo en `Development` y debe contener valores propios de tu máquina:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=unlamstudy;Username=postgres;Password=TU_PASSWORD_LOCAL"
  },
  "Jwt": {
    "Key": "TU_CLAVE_JWT_LOCAL_MINIMO_32_CARACTERES"
  },
  "Otp": {
    "HmacKey": "TU_CLAVE_OTP_LOCAL_MINIMO_32_CARACTERES"
  }
}
```

No incluyas `appsettings.Local.json` en el repositorio ni en una exportación limpia. Si preferís
no tener secretos en archivos del proyecto, usá `dotnet user-secrets` para las claves locales.

### Frontend

```bash
cd frontend
cp .env.example .env
npm install
npm run dev
```

El frontend queda en `http://localhost:5173`.

## Documentación

- [Backend: configuración, endpoints y despliegue en Render](backend/README.md)
- [Frontend: autenticación y despliegue en Vercel](frontend/README.md)
- [Roadmap](ROADMAP.md)

## Flujo de autenticación

1. El alumno se registra con un email `@alumno.unlam.edu.ar`.
2. La API envía un código de 6 dígitos al correo institucional.
3. Al verificar el código se crea la cuenta y se setea la cookie `unlam_session`.
4. En cada login se vuelve a pedir un código.
5. Las peticiones mutables requieren `X-CSRF-Token`.

El JWT **no** se guarda en `localStorage`: viaja en una cookie `HttpOnly`, y el frontend solo
recibe los datos públicos del usuario y el token CSRF.

## Seguridad

- No commitear secretos ni `appsettings.Local.json`.
- En producción configurar `Jwt__Key`, `Otp__HmacKey`, `ConnectionStrings__DefaultConnection`,
  credenciales SMTP y `Cors__AllowedOrigins__0`.
- Para el repositorio nuevo, exportá el árbol de trabajo sin `.git`, `appsettings.Local.json`
  ni `.env`; así el historial arranca limpio y no arrastra secretos.
- Rotar cualquier secreto que se haya usado en el proyecto anterior, aunque ya no esté en el código.
- Usar HTTPS y, si el frontend y la API están en dominios distintos, revisar la sección de
  cookies de terceros en `frontend/README.md`.
