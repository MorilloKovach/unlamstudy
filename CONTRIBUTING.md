# Cómo contribuir a UNLaM Study

Gracias por sumarte. **UNLaM Study** es un proyecto independiente hecho por y para estudiantes de Ingeniería en Informática de la UNLaM (plan vigente). Si recién estás arrancando con Git, GitHub, .NET o React, esta guía te lleva paso a paso.

## 1. Qué tenés que tener instalado
- **Git** (para clonar, crear ramas y subir cambios).
- **.NET SDK 10** (backend ASP.NET Core / EF Core / xUnit).
- **Node.js 22+ y npm** (frontend React 19 + TypeScript + Vite).
- **PostgreSQL** (local o base de pruebas; para tests unitarios no necesitás levantar producción).
- Un editor como **VS Code** (opcional: extensión C# Dev Kit y ESLint/Tailwind).

Verificá que todo responda en consola:
```bash
git --version
dotnet --version
node -v
npm -v
```

## 2. Conseguir el código en tu PC
1. Entrá al repositorio en GitHub y hacé clic en **Fork** para crear tu copia.
2. Cloná **tu fork** (no el repo principal si vas a trabajar desde fork):
   ```bash
   git clone https://github.com/<TU_USUARIO>/unlamstudy.git
   cd unlamstudy
   ```
3. Agregá el repo original como `upstream` para mantenerte al día:
   ```bash
   git remote add upstream https://github.com/markovskyyyy/unlamstudy.git
   ```

## 3. Elegir un issue y crear tu rama
1. Revisá **Issues** y elegí uno abierto (ideal `good first issue` si es tu primer PR). Comentá *"Lo tomo"* para no pisarte con nadie.
2. Actualizá tu `main` local antes de empezar:
   ```bash
   git checkout main
   git fetch upstream
   git merge upstream/main
   ```
3. Creá una rama descriptiva (nunca trabajes directo sobre `main`):
   ```bash
   git checkout -b feat/mapa-correlativas
   ```

## 4. Configuración local (sin tocar secretos)
- **Nunca** subas `.env`, `appsettings.Local.json`, tokens, claves SMTP ni datos/correos reales.
- Usá variables de entorno o archivos locales ignorados por Git para tu conexión de base de datos de desarrollo.

## 5. Probar en local antes de subir
Corré las validaciones de la parte que tocaste (o de ambas si hiciste cambios fullstack):

### Backend (.NET 10)
```bash
cd backend
dotnet restore
dotnet test --no-restore
```

### Frontend (React + Vite)
```bash
cd frontend
npm ci
npm run test -- --run
npm run build
```

> Verificación: ambos comandos deben terminar con código de salida `0` y sin errores de compilación ni tests en rojo.

## 6. Reglas de alcance y datos
- Materias, unidades, correlatividades y seeds deben respetar el plan vigente de Ingeniería en Informática de la UNLaM y validarse contra fuentes/CSV.
- Respetá el anonimato de votaciones, límites de rate/tamaño y sanitización de Markdown/KaTeX (sin HTML crudo ni scripts).

## 7. Commit, push y Pull Request
1. Revisá qué archivos cambiaste:
   ```bash
   git status
   git diff --stat
   ```
2. Hacé commit con un mensaje claro:
   ```bash
   git add .
   git commit -m "feat: agregar filtro de materias habilitadas"
   ```
3. Subí tu rama a tu fork:
   ```bash
   git push -u origin feat/mapa-correlativas
   ```
4. En GitHub, abrí el **Pull Request** hacia `markovskyyyy/unlamstudy` (`main`), indicá qué issue cierra (ej. `Closes #12`), resumí cómo lo probaste y esperá que pasen los checks de CI.