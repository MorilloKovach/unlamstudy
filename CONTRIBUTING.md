# Cómo contribuir a UNLaM Study

Gracias por sumarte. Este es un proyecto independiente para estudiantes de Ingeniería en Informática de la UNLaM (plan vigente), por lo que priorizamos cambios acotados, reproducibles y sin romper el flujo existente.

## Antes de empezar
- Revisá los **Issues** abiertos (especialmente los de `Sprint 2` y `Sprint 3`, o `good first issue`) y comentá cuál vas a tomar para no pisarte con nadie.
- Trabajá siempre sobre una rama nueva (nunca hagas push directo a `main`).
- No subas secretos, tokens, `.env`, `appsettings.Local.json` ni datos personales/correos reales.

## Alcance y datos
- Materias, unidades, correlatividades y seeds deben corresponder al plan vigente de Ingeniería Informática de la UNLaM y validarse contra fuentes/CSV antes de mergear.
- Respetá las reglas de privacidad y anonimato de votaciones, además de los límites y sanitización de Markdown/KaTeX.

## Verificación local
- **Backend (.NET 10):**
  ```bash
  cd backend
  dotnet test
