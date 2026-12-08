# Deploy de UNLaM Study

Guía corta para publicar la API en **Render** y el frontend en **Vercel**.

> UNLaM Study es un proyecto independiente desarrollado por estudiantes. No es un sistema
> oficial ni está avalado formalmente por la UNLaM.

## 1. Backend en Render

Crear un **Web Service** con:

| Campo | Valor |
| --- | --- |
| Repository | tu repositorio de GitHub |
| Root Directory | `backend` |
| Runtime | `Docker` |
| Dockerfile Path | `Dockerfile` |
| Health Check Path | `/health/live` |

Antes del primer deploy, generar dos claves distintas de al menos 32 caracteres:

```powershell
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 48
$rng.GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

Ejecutarlo dos veces: una para `Jwt__Key` y otra para `Otp__HmacKey`. No reutilizar la misma clave.

### Variables obligatorias en Render

| Variable | Ejemplo / valor |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | `Host=<host>;Port=5432;Database=<db>;Username=<user>;Password=<pass>;SSL Mode=Require` |
| `Jwt__Key` | clave aleatoria 1, mínimo 32 caracteres |
| `Otp__HmacKey` | clave aleatoria 2, distinta de `Jwt__Key` |
| `Email__Provider` | `Smtp` |
| `Email__FromAddress` | remitente verificado en Brevo |
| `Email__FromName` | `UNLaM Study` |
| `Email__Smtp__Host` | `smtp-relay.brevo.com` |
| `Email__Smtp__Port` | `2525` (Render bloquea 25/465/587 en el plan free) |
| `Email__Smtp__UserName` | usuario SMTP de Brevo |
| `Email__Smtp__Password` | clave SMTP de Brevo |
| `Email__Smtp__EnableSsl` | `true` |
| `Cors__AllowedOrigins` | `https://<tu-proyecto>.vercel.app` (sin barra final) |
| `Auth__Cookie__Secure` | `true` |
| `Auth__Cookie__SameSite` | `None` |

`Cors__AllowedOrigins` acepta varias URLs separadas por coma. También se puede usar
`Cors__AllowedOrigins__0`, `Cors__AllowedOrigins__1`, etc.

### Variables recomendadas

| Variable | Valor |
| --- | --- |
| `Database__MigrateOnStartup` | `true` en el primer deploy; luego `false` |
| `Limits__MaxRequestBodyBytes` | `4194304` (4 MiB; valor por defecto) |
| `Otp__LoginVerificationIntervalDays` | `30` (días entre verificaciones por correo; `0` pide siempre) |
| `Seed__DemoContent` | `false` en producción |
| `Email__Smtp__TimeoutSeconds` | `15` |

Para crear el primer moderador desde Render, configurar durante el primer deploy:

| Variable | Valor |
| --- | --- |
| `Seed__Moderator__Email` | email del moderador |
| `Seed__Moderator__Password` | contraseña inicial |
| `Seed__Moderator__FullName` | nombre visible |

Después de crear la cuenta, quitar `Seed__Moderator__Password` del panel de Render.

## 2. Frontend en Vercel

Importar el repositorio y configurar:

| Campo | Valor |
| --- | --- |
| Root Directory | `frontend` |
| Framework Preset | `Vite` |
| Build Command | `npm run build` |
| Output Directory | `dist` |

Variable de entorno de **Production** (y Preview si se usan previews):

| Variable | Valor |
| --- | --- |
| `VITE_API_URL` | `https://<tu-servicio>.onrender.com` |

Sin barra final y con `https://`. El build falla a propósito si se intenta publicar apuntando a
`localhost` o a una URL sin HTTPS. Si se usa un rewrite de Vercel hacia Render, dejar
`VITE_API_URL` vacía.

`vercel.json` ya incluye el fallback de SPA para rutas como `/dashboard` o `/guides/:id`.

## 3. Verificación en vivo

Reemplazar `<api>` y `<frontend>` por los dominios reales.

```powershell
curl.exe -i https://<api>/health/live
curl.exe -i https://<api>/health
curl.exe -i -X OPTIONS https://<api>/api/subjects `
  -H "Origin: https://<frontend>" `
  -H "Access-Control-Request-Method: GET"
```

Resultados esperados:

- `/health/live` responde `200` con `"status":"Healthy"`.
- `/health` responde `200` y el check `database` en `Healthy`.
- El preflight responde `204` e incluye `Access-Control-Allow-Origin: https://<frontend>`.

> En el plan free de Render el servicio se suspende por inactividad: el primer request puede tardar
> entre 30 y 60 segundos. Si `/health/live` no responde de inmediato, reintentar antes de asumir un
> error de deploy.

Probar el flujo real:

1. Abrir el frontend y registrarse con un email `@alumno.unlam.edu.ar`.
2. Confirmar que llega el código OTP y que el registro crea la sesión.
3. Cerrar sesión y volver a entrar: el login debe pedir un código nuevo.
4. Verificar en DevTools que la cookie `unlam_session` es `HttpOnly`, `Secure` y `SameSite=None`.
5. Confirmar que un `POST` autenticado sin `X-CSRF-Token` responde `403`.
6. Entrar con un moderador, aprobar un aporte y comprobar que el autor recibe la reputación.

## 4. Notas de seguridad

- No commitear `appsettings.Local.json`, `.env`, claves SMTP ni cadenas de conexión.
- Rotar `Jwt__Key`, `Otp__HmacKey` y las credenciales SMTP si estuvieron expuestas.
- Swagger queda deshabilitado automáticamente en `Production`.
- El frontend y la API deben usar HTTPS.
- Si el navegador bloquea cookies de terceros (Safari/iOS), usar un rewrite de Vercel para que la
  API quede bajo el mismo origen.
