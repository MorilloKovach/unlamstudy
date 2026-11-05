# UNLaM Study - Backend

API REST para la plataforma de estudio de **Ingeniería en Informática (UNLaM)**.
Construida con **.NET 10**, **PostgreSQL + EF Core**, arquitectura por capas y **TDD**.

La autenticación usa un **código OTP de 6 dígitos enviado al correo institucional en cada inicio de sesión**.
La sesión se transporta en una cookie `HttpOnly` (`unlam_session`), no en `localStorage`, y las
peticiones mutables requieren el header `X-CSRF-Token`.

## Arquitectura

```
UnlamStudy.Domain          -> Entidades, enums y reglas de negocio (sin dependencias)
UnlamStudy.Application     -> DTOs, abstracciones, casos de uso y settings
UnlamStudy.Infrastructure  -> EF Core + PostgreSQL, repositorios, BCrypt, JWT, OTP y email
UnlamStudy.Api             -> Controladores REST, Swagger, middlewares y cookie de sesión
*.Tests                    -> xUnit + FluentAssertions + Moq
```

Dependencias: `Api -> Application + Infrastructure`, `Infrastructure -> Application -> Domain`.

## Requisitos

- .NET SDK 10
- PostgreSQL 15+
- (Opcional) una base de datos `unlamstudy`

## Configuración

`appsettings.json` **no contiene secretos**: en producción la API falla al arrancar si faltan las
variables obligatorias. `appsettings.Development.json` solo trae valores de plantilla; para
ejecutar la API localmente completá `appsettings.Local.json` (ignorado por Git) o configurá
`dotnet user-secrets` con tus credenciales.

Variables principales (en Render se cargan como *Environment Variables*):

| Variable | Obligatoria | Descripción |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | Sí | Cadena de PostgreSQL. En Render usá la **Internal Database URL**. |
| `Jwt__Key` | Sí | Clave de firma del JWT, mínimo 32 caracteres. |
| `Jwt__Issuer` / `Jwt__Audience` | Sí | `UnlamStudy.Api` / `UnlamStudy.Client`. |
| `Jwt__ExpiryMinutes` | No | Duración de la sesión. Por defecto `60`. |
| `Otp__HmacKey` | Sí | Clave HMAC para hashear los códigos, mínimo 32 caracteres. Distinta de `Jwt__Key`. |
| `Otp__CodeLifetimeMinutes` | No | Vigencia del código. Por defecto `10`. |
| `Otp__MaxAttempts` | No | Intentos por código. Por defecto `5`. |
| `Otp__ResendCooldownSeconds` | No | Espera para reenviar. Por defecto `60`. |
| `Email__Provider` | Sí | `Smtp` en producción; `Logging` solo en Development. |
| `Email__FromAddress` | Sí (SMTP) | Remitente verificado en Brevo. |
| `Email__FromName` | No | Nombre visible. Por defecto `UNLaM Study`. |
| `Email__Smtp__Host` | Sí (SMTP) | `smtp-relay.brevo.com` para Brevo. |
| `Email__Smtp__Port` | No | `587`. |
| `Email__Smtp__UserName` / `Email__Smtp__Password` | Sí (SMTP) | Credenciales SMTP de Brevo (la clave SMTP, no la contraseña de la cuenta). |
| `Email__Smtp__EnableSsl` | No | `true`. |
| `Auth__Cookie__Secure` | Sí en prod | `true` en producción. |
| `Auth__Cookie__SameSite` | Sí en prod | `None` cuando frontend y API están en dominios distintos. |
| `Cors__AllowedOrigins__0` | Sí en prod | URL exacta del frontend, por ejemplo `https://unlam-study.vercel.app`. |
| `Database__MigrateOnStartup` | No | `true` para aplicar migraciones al arrancar en Render. |
| `Seed__Moderator__Email` / `Seed__Moderator__Password` | No | Crea una cuenta moderadora inicial. **No promueve cuentas existentes.** |
| `Seed__DemoContent` | No | Carga el contenido de demostración. Por defecto `true` en Development y `false` en Production. |

Para generar secretos:

```bash
openssl rand -base64 48
```

o en PowerShell:

```powershell
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

En local podés crear `backend/UnlamStudy.Api/appsettings.Local.json` con tus valores.
El archivo se carga solo en `Development`, está en `.gitignore` y no se publica:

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

Las claves deben tener al menos 32 caracteres. No uses estos valores de plantilla en producción
ni incluyas `appsettings.Local.json` en el repositorio o en una exportación limpia. La fábrica de
diseño de EF Core también lee ese archivo o la variable `ConnectionStrings__DefaultConnection`,
así que `dotnet ef database update` funciona sin exportar la cadena manualmente.

## Base de datos (migraciones)

La herramienta `dotnet-ef` está declarada como herramienta local (`.config/dotnet-tools.json`).
La migración `AddEmailOtpAuthentication` crea `AuthChallenges`, `OtpRequestLogs` y agrega
`Users.EmailVerifiedAt`.

```bash
# Restaurar la herramienta local
dotnet tool restore

# Aplicar las migraciones
dotnet ef database update --project UnlamStudy.Infrastructure --startup-project UnlamStudy.Infrastructure

# Crear una nueva migración
dotnet ef migrations add <Nombre> --project UnlamStudy.Infrastructure --startup-project UnlamStudy.Infrastructure --output-dir Persistence/Migrations
```

En Render podés activar `Database__MigrateOnStartup=true` para que la API aplique las
migraciones al arrancar. En local se recomienda ejecutar `dotnet ef database update`.

> Al iniciar, la API ejecuta de forma idempotente la carga de las **14 materias de 1er año**
> (carrera 201 - Plan Nuevo). Si la base no está disponible, la API igualmente arranca.
> Las unidades de cada materia salen del seed; al iniciar se sincronizan contra la base
> (renombra, agrega o quita unidades según el caso). Las materias con unidades tomadas del
> cronograma real de cátedra (2.º cuatrimestre 2026) son `03624`, `03625`, `03627`, `03632` y `00901`.
>
> El **usuario moderador** es opcional: se crea solo si configurás
> `Seed__Moderator__Email` y `Seed__Moderator__Password`. No se promueve automáticamente
> una cuenta existente; un cambio de rol debe ser una acción administrativa explícita.
>
> El **contenido de demostración** (examen de Inglés, guías de Introducción a los Proyectos
> y práctica de Álgebra) se carga por defecto en `Development`; en Production está desactivado.
> Para incluirlo en una demo desplegada, configurá `Seed__DemoContent=true` junto con un
> usuario moderador en `Seed__Moderator__Email` / `Seed__Moderator__Password`; sin moderador
> solo se cargan las materias y sus unidades.

## Ejecutar

```bash
dotnet run --project UnlamStudy.Api
```

- API: `http://localhost:5074`
- Swagger UI: `http://localhost:5074/swagger`
- Health checks: `/health` y `/health/live`

En desarrollo el proveedor de correo es `Logging`: el código OTP se imprime en la consola de la
API con nivel `Warning`, sin enviar correos reales. Para probar el flujo completo:

1. `POST /api/auth/register` con un email `@alumno.unlam.edu.ar`.
2. Copiar el `challengeId` y el código que aparece en el log.
3. `POST /api/auth/register/verify` con `{ "challengeId": "...", "code": "123456" }`.
4. La API responde con `{ user, csrfToken }` y setea la cookie `unlam_session`.

Para Swagger podés copiar el valor de la cookie `unlam_session` y usarlo como
`Bearer <valor>` en **Authorize**. El flujo normal del frontend usa la cookie. En peticiones
protegidas por cookie, los métodos `POST`, `PUT`, `PATCH` y `DELETE` requieren `X-CSRF-Token`.

## Tests

```bash
dotnet test
```

Estado actual: **317 tests** (Domain 169 · Application 98 · Api 50), todos pasando.

## Autenticación

| Método | Ruta | Auth | Descripción |
| --- | --- | --- | --- |
| POST | `/api/auth/register` | Anónimo | Valida datos y envía un código de registro (202) |
| POST | `/api/auth/register/verify` | Anónimo | Verifica el código, crea la cuenta y setea la cookie |
| POST | `/api/auth/login` | Anónimo | Valida email/contraseña y envía un código (202) |
| POST | `/api/auth/login/verify` | Anónimo | Verifica el código y setea la cookie |
| POST | `/api/auth/otp/resend` | Anónimo | Reenvía el código de un desafío vigente (cooldown 60 s) |
| GET | `/api/auth/session` | Cookie | Devuelve `{ user, csrfToken }` |
| POST | `/api/auth/logout` | Cookie + CSRF | Elimina la cookie de sesión |

Reglas:

- Solo se aceptan emails `@alumno.unlam.edu.ar` (no `@unlam.edu.ar`).
- Código de 6 dígitos, vigencia 10 minutos, máximo 5 intentos y reenvío cada 60 segundos.
- Límites adicionales por email e IP para evitar abuso del envío de correos.
- El código se guarda hasheado con HMAC-SHA256; nunca se persiste en claro.
- Contraseñas: mínimo 10 caracteres y máximo 72 bytes (límite de BCrypt).
- La sesión es una cookie `HttpOnly`; el JWT nunca se devuelve en el cuerpo.
- El claim `csrf` viaja dentro del JWT y el frontend lo envía como `X-CSRF-Token`.

## Endpoints

| Método | Ruta | Auth | Descripción |
| --- | --- | --- | --- |
| GET | `/api/subjects?year=1` | Anónimo | Materias del año indicado; con sesión agrega `isMine` |
| GET | `/api/subjects/{id}/units` | Anónimo | Unidades de una materia |
| POST | `/api/subjects/{id}/mine` | Cookie + CSRF | Agrega la materia a "Mis materias" del alumno (idempotente) |
| DELETE | `/api/subjects/{id}/mine` | Cookie + CSRF | Quita la materia de "Mis materias" del alumno (idempotente) |
| POST | `/api/resources` | Cookie + CSRF | Crea un recurso en estado `Pending` |
| GET | `/api/resources/unit/{unitId}` | Anónimo | Recursos `Approved` de una unidad |
| GET | `/api/moderation/pending-resources` | Moderator/Admin | Recursos pendientes |
| PATCH | `/api/moderation/resources/{id}/approve` | Moderator/Admin | Aprueba y otorga +10 de reputación |
| PATCH | `/api/moderation/resources/{id}/reject` | Moderator/Admin | Rechaza un recurso |
| POST | `/api/exams` | Cookie + CSRF | Importa un examen desde JSON en estado `Pending` |
| GET | `/api/exams/subject/{subjectId}` | Anónimo | Exámenes `Approved` de una materia |
| GET | `/api/exams/{id}` | Anónimo | Detalle de un examen aprobado (para rendirlo) |
| POST | `/api/exams/grade` | Anónimo | Corrige respuestas y devuelve la nota |
| GET | `/api/moderation/pending-exams` | Moderator/Admin | Exámenes pendientes |
| PATCH | `/api/moderation/exams/{id}/approve` | Moderator/Admin | Aprueba y otorga +10 de reputación |
| PATCH | `/api/moderation/exams/{id}/reject` | Moderator/Admin | Rechaza un examen |
| POST | `/api/guides` | Cookie + CSRF | Importa una guía desde JSON (Moderator/Admin: publica directo) |
| PUT | `/api/guides/{id}` | Moderator/Admin | Reemplaza el contenido de una guía |
| GET | `/api/guides/subject/{subjectId}` | Anónimo | Guías `Approved` de una materia |
| GET | `/api/guides/{id}` | Anónimo | Detalle de una guía (las no aprobadas solo Moderator/Admin) |
| GET | `/api/guides/{id}/source` | Moderator/Admin | JSON canónico de la guía para editar |
| POST | `/api/guides/{id}/check` | Anónimo | Corrige una respuesta y devuelve la correcta + explicación |
| GET | `/api/moderation/pending-guides` | Moderator/Admin | Guías pendientes |
| PATCH | `/api/moderation/guides/{id}/approve` | Moderator/Admin | Aprueba y otorga +10 de reputación |
| PATCH | `/api/moderation/guides/{id}/reject` | Moderator/Admin | Rechaza una guía |

## Reglas de negocio implementadas

- El **email debe pertenecer a `@alumno.unlam.edu.ar`**; caso contrario se lanza `DomainException`.
- Las contraseñas se hashean con **BCrypt.Net-Next**.
- Los recursos se crean en estado `Pending`.
- Al **aprobar** un recurso, su autor recibe **+10 puntos de reputación** (una sola vez).
- El JWT incluye los claims `UserId`, `Email`, `Role` y `csrf`.

### Exámenes (parciales)

- El contenido del examen viaja como **JSON**; el importador es **tolerante** (acepta alias y
  variantes de formato) y devuelve un mensaje de error claro si no puede interpretarlo.
- Se guarda el **JSON canónico** del examen en una columna `jsonb`.
- Tipos de sección: `MultipleChoice`, `ClozeChoice`, `Cloze`, `Matching`, `Unscramble`, `Dialogue`, `Open`.
- La **sección abierta se autoevalúa**: el alumno marca `correct` / `partial` / `incorrect`
  (puntaje completo / mitad / 0).
- Los ítems de autoevaluación exponen su **resolución modelo** (`model` en el detalle); el
  reproductor permite verla con "Ver resolución" **antes** de marcar, para comparar primero.
- Formato **"de desarrollo"** para materias con ejercicios abiertos (matemática, física, etc.):
  un arreglo `ejercicios` con `enunciado` e `incisos` (`inciso`, `descripcion` y `solucion`
  opcional; `puntos` por ejercicio o inciso). Cada ejercicio se convierte en una sección abierta.
- Los textos admiten **LaTeX en línea** (`$...$` o `\(...\)`): el frontend lo renderiza con
  **KaTeX** (matrices, vectores, fracciones) en enunciados, opciones y resoluciones.
- Las demás respuestas se comparan **ignorando mayúsculas, tildes y puntuación**; los ítems sin
  responder no suman puntos.
- Escalas de nota:
  - `porcentaje` (por defecto): `1-100` → `1-10` de forma lineal.
  - `unlam_ingles`: bandas `96-100→10 · 86-95→9 · 76-85→8 · 70-75→7 · 66-69→6 · 56-65→5 · 50-55→4 · 0-49→2`.
  - Cualquier otra escala con bandas personalizadas.
- El endpoint de corrección acepta respuestas de **varios exámenes a la vez** (habilita la
  práctica mixta).

### Guías de estudio

- Una guía es un **resumen de la materia dividido en temas**; cada tema tiene bloques de lectura
  (`subtitulo`, `parrafo`, `lista`), una ronda de Verdadero/Falso y una de Multiple Choice.
- Cada pregunta incluye su **explicación**, que se muestra al estudiante cuando responde mal.
- El JSON canónico usa las claves `titulo`, `descripcion` y `temas` (`numero`, `titulo`,
  `contenido`, `verdadero_falso`, `multiple_choice`); el importador acepta alias habituales.
- La corrección es **server-side y por pregunta**: el detalle público nunca expone las respuestas
  correctas ni las explicaciones.
- Un **moderador o admin** publica sus guías directamente (auto-aprobadas); las de un alumno
  quedan `Pending` hasta que se aprueban (+10 de reputación al autor).
- `PUT /api/guides/{id}` permite **editar** una guía (por ejemplo, ajustar el resumen) usando el
  JSON canónico que devuelve `GET /api/guides/{id}/source`.

### Mis materias

- Cada alumno marca materias como **"estoy cursando"** (tabla `UserSubjects`, única por par
  usuario-materia); el dashboard las muestra primero en la sección **"Mis materias"**.
- `POST` y `DELETE /api/subjects/{id}/mine` son **idempotentes** y requieren sesión.

## Despliegue en Render

La API incluye un `Dockerfile` en `backend/` y escucha en el puerto que Render inyecta
(`PORT`) o en `8080` dentro del contenedor.

1. Crear un **Web Service** en Render con:
   - Root Directory: `backend`
   - Runtime: `Docker`
   - Dockerfile Path: `Dockerfile`
   - Health Check Path: `/health/live`
2. Crear una base **PostgreSQL** en Render y copiar la **Internal Database URL**. Si Render la
   entrega como `postgres://usuario:clave@host/base`, convertila al formato de Npgsql:
   `Host=host;Port=5432;Database=base;Username=TU_USUARIO;Password=TU_PASSWORD;SSL Mode=Require`.
3. Configurar las variables de la tabla de configuración. Como mínimo:
   `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Otp__HmacKey`,
   `Email__Provider=Smtp`, `Email__FromAddress`, `Email__Smtp__Host`,
   `Email__Smtp__UserName`, `Email__Smtp__Password`, `Cors__AllowedOrigins__0`,
   `Auth__Cookie__Secure=true` y `Auth__Cookie__SameSite=None`.
4. Para aplicar la migración en el primer deploy, agregar `Database__MigrateOnStartup=true`.
   Luego se puede dejar en `false`.
5. Verificar `/health` y `/health/live`.

### Correo con Brevo (plan gratuito)

1. Crear una cuenta en Brevo y verificar el remitente (`Email__FromAddress`).
2. Crear una clave SMTP y usarla en `Email__Smtp__UserName` / `Email__Smtp__Password`.
3. Host `smtp-relay.brevo.com`, puerto `587`, SSL habilitado.
4. Sin un remitente verificado la API no puede enviar códigos reales y responde `503`.

> El plan gratuito de Brevo tiene un límite diario de envíos. Para una demo alcanza, pero
> conviene no usar direcciones institucionales reales de terceros sin autorización.

## Seguridad antes de una demo pública

- Rotar `Jwt__Key`, `Otp__HmacKey` y las credenciales SMTP; no reutilizar las de desarrollo.
- Para el repositorio nuevo, no importes la carpeta `.git` anterior: exportá solo el árbol de trabajo.
- No commitear `appsettings.Local.json`, `.env` ni claves SMTP.
- Usar HTTPS en frontend y API. La cookie de producción debe ser `Secure=true` y
  `SameSite=None` si los dominios son distintos.
- Si el navegador bloquea cookies de terceros (Safari/iOS), publicar el frontend con un
  rewrite de Vercel hacia Render para que la API quede bajo el mismo origen.

## Flujo TDD

Cada capa se desarrolló en ciclos **Red → Green → Refactor**:

```bash
dotnet test UnlamStudy.Domain.Tests        # 169 tests
dotnet test UnlamStudy.Application.Tests   # 98 tests
dotnet test UnlamStudy.Api.Tests           # 50 tests
```
