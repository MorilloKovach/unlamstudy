# 🎓 UNLaM Study - Roadmap de Desarrollo

## Visión General
Plataforma centralizada e interactiva para estudiantes de Ingeniería Informática de la UNLaM (plan vigente). Permite gestionar el avance académico, consultar correlatividades, acceder a apuntes y guías por materia, practicar con parciales pasados y compartir progreso con compañeros.

> **Estado actual de la autenticación:** el login pide un código OTP enviado al correo
> `@alumno.unlam.edu.ar` al registrarse y, después, solo cuando pasó la ventana de confianza
> (30 días por defecto). La sesión viaja en una cookie `HttpOnly`.
> Las menciones a JWT en `localStorage` que aparecen más abajo son parte del historial del
> sprint y no describen el flujo vigente.

---

## 🚀 Sprint 1: Fundamentos, Autenticación y Moderación de Recursos (MVP) ✅
**Objetivo:** Tener la base funcional con TDD, autenticación restringida a la UNLaM y carga/aprobación de links de estudio de 1er año.

> **Estado:** completado. Stack real: **.NET 10** (ASP.NET Core + EF Core) + PostgreSQL, y React 19 + TS + Vite + Tailwind v4.

* **Backend (.NET 10 + PostgreSQL + EF Core):**
  - ✅ Configuración de DbContext y migraciones PostgreSQL (`InitialCreate`).
  - ✅ TDD en Entidades del Dominio (`User`, `Subject`, `Unit`, `Resource`) — 42 tests.
  - ✅ Auth: Registro y Login JWT. Validación estricta del dominio `@alumno.unlam.edu.ar`.
  - ✅ Roles y Permisos: `Student`, `Moderator`, `Admin`.
  - ✅ Endpoint de Materias: carga inicial de las **14 materias de 1er año** (carrera 201, Plan Nuevo).
  - ✅ Unidades de las materias cursadas (`03624`, `03625`, `03627`, `03632`, `00901`) rearmadas según los **cronogramas reales de cátedra**; sincronización idempotente de unidades al iniciar (renombra, agrega y quita según el seed).
  - ✅ Recursos (`Resource`) con estado `Pending`, `Approved`, `Rejected`.
  - ✅ Panel de Moderación: endpoints para aprobar (+10 reputación) o rechazar recursos.
* **Frontend (React + TS + Tailwind):**
  - ✅ Layout base y Routing (React Router 7).
  - ✅ Pantallas de Login y Registro con manejo de errores y JWT en LocalStorage.
  - ✅ Dashboard de 1er Año: vista Materia → Unidades → Links a apuntes/recursos.
  - ✅ Formulario para enviar nuevos links de estudio.
  - ✅ Vista de Moderación para rol `Moderator`/`Admin`.

### Materias de 1er año (carrera 201 - Plan Nuevo)
`03621` Matemática Discreta · `03622` Análisis Matemático I · `03623` Programación Inicial ·
`03624` Introducción a los Sistemas de Información · `03625` Sistemas de Numeración ·
`03626` Principios de Calidad de Software · `00901` Inglés Nivel I · `00911` Computación Nivel I ·
`03627` Álgebra y Geometría Analítica I · `03628` Física I · `03629` Programación Estructurada Básica ·
`03630` Introducción a la Gestión de Requisitos · `03631` Fundamentos de Sistemas Embebidos ·
`03632` Introducción a los Proyectos Informáticos

---

## 📝 Sprint 1.5: Motor de Parciales (exámenes jugables) y escala de notas UNLaM ✅
**Objetivo:** Permitir que los alumnos importen parciales pasados en JSON, los rindan online y obtengan una nota con la escala de la UNLaM.

> **Estado:** completado. Suite de tests: **Domain 106 · Application 39 · Api 18 = 163** (xUnit + FluentAssertions + Moq).

* **Backend (Dominio + Aplicación):**
  - ✅ Agregado `Exam` (aprobación/rechazo) con el contenido del examen guardado como JSON canónico (`jsonb`).
  - ✅ Modelo de examen: secciones `MultipleChoice`, `ClozeChoice`, `Cloze`, `Matching`, `Unscramble`, `Dialogue` y `Open`.
  - ✅ Importador tolerante (`ExamJson`) que acepta alias/variantes de formato y devuelve errores claros.
  - ✅ Corrección server-side: respuestas abiertas se autoevalúan (Bien / Más o menos / No); las demás se comparan ignorando mayúsculas, tildes y puntuación.
  - ✅ Escalas de nota: **Inglés (bandas UNLaM)** y **porcentual genérica 1-100 → 1-10** (configurable por examen).
  - ✅ Moderación de exámenes con la misma lógica que los recursos (+10 de reputación al autor).
* **Backend (API):**
  - ✅ `POST /api/exams` (importar), `GET /api/exams/subject/{id}`, `GET /api/exams/{id}`, `POST /api/exams/grade`.
  - ✅ `GET /api/moderation/pending-exams`, `PATCH /api/moderation/exams/{id}/approve|reject`.
  - ✅ Seed de un examen de ejemplo aprobado en **Inglés Nivel I** (`00901`).
  - ✅ Migración `AddExams`.
* **Frontend (React + TS + Tailwind):**
  - ✅ Toggle de contraseña (mostrar/ocultar) en Login y Registro.
  - ✅ Página de importación de exámenes (pegar JSON + selección de materia, con ejemplo).
  - ✅ Reproductor de examen con widgets por tipo de sección y corrección + nota.
  - ✅ **Práctica rápida** (secciones al azar de un examen) y **práctica mixta** (secciones de varios exámenes de la materia).
  - ✅ Panel de moderación con pestañas Recursos / Exámenes.

---

## 📖 Sprint 1.6: Guías de Estudio (resumen por temas con rondas de preguntas) ✅
**Objetivo:** Permitir subir un resumen de la materia dividido en temas; el estudiante lo recorre tema por tema: lectura → ronda de Verdadero/Falso → ronda de Multiple Choice, con feedback y explicación al responder mal.

> **Estado:** completado. Suite de tests: **Domain 151 · Application 63 · Api 31 = 245** (xUnit + FluentAssertions + Moq).

* **Backend (Dominio + Aplicación):**
  - ✅ Agregado `StudyGuide` (nivel materia, aprobación/rechazo como recursos y exámenes) con el resumen guardado como JSON canónico (`jsonb`).
  - ✅ Modelo de guía: temas con bloques de lectura (`subtitulo`, `parrafo`, `lista`), ronda de Verdadero/Falso y ronda de Multiple Choice, cada pregunta con su explicación.
  - ✅ Importador tolerante (`GuideJson`) con alias de propiedades y formatos alternativos; emisor canónico (`GuideSerializer`) que re-importa sin pérdida.
  - ✅ Corrección server-side por pregunta (`CheckAnswer`): devuelve si acertó, la respuesta correcta y la explicación; el detalle público no expone respuestas.
  - ✅ Moderación de guías con la misma lógica que recursos/exámenes (+10 de reputación al autor); todas las subidas quedan pendientes y otro moderador/admin debe aprobarlas (nadie puede aprobar la propia).
* **Backend (API):**
  - ✅ `POST /api/guides` (importar), `PUT /api/guides/{id}` (editar), `GET /api/guides/subject/{id}`, `GET /api/guides/{id}`, `GET /api/guides/{id}/source` (JSON canónico para editar), `POST /api/guides/{id}/check`.
  - ✅ `GET /api/moderation/pending-guides`, `PATCH /api/moderation/guides/{id}/approve|reject`.
  - ✅ Seed de la guía completa de **Introducción a los Proyectos Informáticos** (`03632`): 8 temas, 97 preguntas con explicaciones.
  - ✅ Seed adicional con la guía **"Primer parcial — Repaso de los 2 temas"**: el primer parcial tomado la semana pasada (temas 1 y 2, 40 preguntas convertidas a Verdadero/Falso y Multiple Choice, con distractores completados donde faltaban).
  - ✅ Seed de **2 exámenes jugables** ("Primer parcial — Tema 1/Tema 2") generados desde las mismas preguntas de la guía, para rendirlos desde "Exámenes y práctica".
  - ✅ Migración `AddStudyGuides`.
* **Frontend (React + TS + Tailwind):**
  - ✅ Reproductor de guía (`GuideRunner`): lectura del tema, ronda de Verdadero/Falso, ronda de Multiple Choice, feedback inmediato con explicación al fallar, botón "Ver resumen" y pantalla final con puntajes y opción de repetir.
  - ✅ Página de importación de guías (pegar JSON, subir archivo `.json`, cargar ejemplo) con aviso de revisión por otro moderador/admin y bloqueo visual de la aprobación propia en el panel.
  - ✅ Página de edición (solo Moderator/Admin) que carga el JSON canónico y guarda con `PUT`.
  - ✅ Panel "Guías de estudio" en la materia y pestaña "Guías" en el panel de moderación.

---

## ⭐ Sprint 1.7: "Mis materias" — materias en curso primero ✅
**Objetivo:** Que cada alumno marque las materias que está cursando y las vea primero en el dashboard.

> **Estado:** completado. Suite de tests: **Domain 155 · Application 70 · Api 34 = 259** (xUnit + FluentAssertions + Moq).

* **Backend (Dominio + Aplicación):**
  - ✅ Agregado `UserSubject` (par único usuario-materia) para registrar las materias en curso; migración `AddUserSubjects`.
  - ✅ Endpoints idempotentes `POST`/`DELETE /api/subjects/{id}/mine`; `GET /api/subjects` agrega `IsMine` cuando la petición viene con token.
* **Frontend (React + TS + Tailwind):**
  - ✅ Menú de tres puntos en cada card del dashboard (con sesión iniciada) para agregar/quitar la materia de "Mis materias".
  - ✅ Sección **"Mis materias"** primero en el listado, con "Otras materias" debajo.

---

## ✏️ Sprint 1.8: Parciales de desarrollo (matemática) con resolución modelo ✅
**Objetivo:** Que las materias con ejercicios abiertos (matemática, física, etc.) también se puedan practicar: ejercicios con incisos, resolución modelo y autoevaluación.

> **Estado:** completado. Suite de tests: **Domain 159 · Application 73 · Api 34 = 266** (xUnit + FluentAssertions + Moq).

* **Backend (Dominio + Aplicación):**
  - ✅ Importador tolerante extendido: formato **"de desarrollo"** (`ejercicios` → `enunciado` + `incisos`), con `solucion`/`resolucion` por inciso, `puntos` por ejercicio y títulos por defecto.
  - ✅ Los ítems autoevaluados exponen su **resolución modelo** en el detalle (`model`); los ítems con corrección automática siguen ocultando la respuesta.
  - ✅ Seed de la práctica del primer parcial de **Álgebra y Geometría Analítica I** (`03627`): 4 ejercicios, 8 incisos con resolución modelo.
* **Frontend (React + TS + Tailwind):**
  - ✅ **"Ver resolución"** antes de corregir en las secciones abiertas (y visible al terminar); 2 puntos por inciso para que "Más o menos" acredite la mitad.
  - ✅ Las secciones numeradas se titulan **"Ejercicio N"**.
  - ✅ Render de fórmulas **LaTeX en línea** (`$...$`, `\(...\)`) con **KaTeX** en enunciados, opciones y resoluciones.
  - ✅ Ejemplo de desarrollo en la página de importación de exámenes.

---

## 📚 Sprint 1.9: Apuntes colaborativos en Markdown con propuestas de edición ✅
**Objetivo:** Reemplazar los links sueltos por apuntes legibles dentro de cada unidad, con creación moderada, propuestas de mejora y comparación en el panel de moderación.

> **Estado:** completado. Suite de tests: **Domain 199 · Application 111 · Api 57 = 367** (xUnit + FluentAssertions + Moq).

* **Backend (Dominio + Aplicación):**
  - ✅ `Resource` extendido con `Content`, `Version`, `UpdatedAt` y `LastEditorId`; nuevo tipo `ResourceType.Note` (los links heredados se conservan).
  - ✅ Agregado `NoteEditProposal` con `BaseVersion`, estados `Pending`/`Approved`/`Rejected`, revisión y motivo; índice único parcial para una propuesta pendiente por usuario y apunte.
  - ✅ Validación de Markdown (`MarkdownContentValidator`): límites de longitud y rechazo de HTML, manejadores de eventos y esquemas peligrosos.
  - ✅ Aprobación de propuestas solo si `BaseVersion` coincide con la versión vigente (**409 Conflict** si el apunte cambió); `Version` actúa como token de concurrencia.
  - ✅ Bloqueo de autoaprobación, rechazo de propuestas sin cambios reales y +5 de reputación por edición aprobada.
  - ✅ Límites de abuso: 5 aportes cada 15 minutos y 20 cada 24 horas (apuntes + propuestas).
* **Backend (API):**
  - ✅ `POST /api/resources/notes`, `GET /api/resources/{id}`, `POST /api/resources/{id}/proposals`.
  - ✅ `GET /api/moderation/pending-note-proposals`, `PATCH /api/moderation/note-proposals/{id}/approve|reject`.
  - ✅ Migración `AddCollaborativeNotes`.
* **Frontend (React + TS + Tailwind):**
  - ✅ Lectura inline de apuntes aprobados por unidad con `MarkdownView` (GFM, tablas, código y KaTeX).
  - ✅ Editor Markdown con barra de formato, vista previa y contador; página de creación de apuntes.
  - ✅ Página de propuesta precargada con el contenido actual y resumen opcional.
  - ✅ Pestaña "Propuestas" en moderación con comparación actual vs propuesta, autor, versión base y decisión.
  - ✅ Render sin HTML crudo (`skipHtml`, sin `rehype-raw`), enlaces solo `http/https` e imágenes bloqueadas.

---

## 🎓 Sprint 1.10: Materias aprobadas, notas finales y separación de estados ✅
**Objetivo:** Separar "Mis materias" de "Materias aprobadas", permitir aprobar cualquier materia con o sin nota y editar la nota desde el perfil sin desaprobar.

> **Estado:** completado. Suite backend: **Domain 212 · Application 131 · Api 69 = 412** (xUnit + FluentAssertions + Moq); frontend: **22 tests** de helpers con Vitest.

* **Backend (Dominio + Aplicación):**
  - ✅ `UserSubject` representa un único estado: en curso (`ApprovedAt == null`) o aprobada (`ApprovedAt != null`); aprobar sin nota es válido y `IsApproved` depende de `ApprovedAt`.
  - ✅ `SetGrade` edita la nota de una materia ya aprobada conservando la fecha; desaprobar elimina la fila para que la materia quede libre.
  - ✅ `GET /api/subjects/all` y mapeo de `IsMine`/`IsApproved` para separar secciones de cualquier año.
  - ✅ Perfil con `approvedSubjectCount`, `averageSubjectGrade` y listado de aprobadas; el promedio ignora notas nulas.
  - ✅ Sin migración adicional: `Grade` y `ApprovedAt` ya eran nullable en `AddUserSubjectApproval`.
* **Frontend (React + TS + Tailwind):**
  - ✅ Dashboard con "Mis materias" primero, "Materias aprobadas" en una sección secundaria destacada y catálogo libre debajo.
  - ✅ Menú de tarjetas para aprobar con o sin nota, editar la nota y quitar la aprobación sin entrar al detalle.
  - ✅ Perfil con listado editable de aprobadas, indicador "Sin nota" y promedio recalculado al instante.
  - ✅ Helpers de agrupación, filtro, validación de nota y promedio cubiertos con Vitest (`npm run test`).

---

## 🗺️ Sprint 2: Plan Completo de Ingeniería Informática y Mapa de Correlativas Interactivo
**Objetivo:** Cargar todas las materias de 2do a 5to año de Ingeniería Informática (plan vigente) y construir un mapa interactivo de correlatividades conectado al historial del alumno.

* **Backend:**
  - ✅ Seed completo de materias de 2do, 3er, 4to y 5to año de Ingeniería Informática (datos validados a partir de plan oficial / CSV).
  - Modelado de correlatividades (`SubjectPrerequisite`: materias requeridas para cursar/aprobar y materias que desbloquea hacia adelante).
  - Endpoint de estado académico / árbol de correlatividades que calcule automáticamente por usuario qué materias están **Aprobadas**, **Habilitadas para cursar** o **Bloqueadas**.
* **Frontend:**
  - Mapa interactivo de correlativas por año y cuatrimestre con estados visuales según el progreso real del alumno.
  - Filtro rápido de **"Qué materias ya puedo cursar"**.
  - En el detalle de cada materia: vista de correlativas previas requeridas y materias posteriores que desbloquea.

---

## 📊 Sprint 3: Votación Anónima de Dificultad y Simulador de Carga ("Sistema Puntaje")
**Objetivo:** Reemplazar la planilla comunitaria estática por un sistema integrado y anónimo de dificultad/modalidad recomendada, más un calculador de carga del cuatrimestre.

* **Backend:**
  - Entidad de votación anónima por materia y usuario autenticado (1 voto por alumno para evitar duplicados, sin exponer ni vincular públicamente qué votó cada usuario).
  - Seed inicial de datos históricos importados y validados desde CSV/Excel (votos previos de dificultad `Fácil` a `Difícil` y modalidad recomendada `Cuatrimestre`, `Verano`, `Libre`).
  - Cálculo agregado de dificultad promedio y modalidad más recomendada por materia.
* **Frontend:**
  - Widget en cada materia para emitir/actualizar voto anónimo de dificultad y modalidad recomendada, viendo el consenso de los estudiantes.
  - **Simulador de carga del cuatrimestre ("Sistema Puntaje"):** cálculo automático sobre "Mis materias" (en curso) y modo simulador/borrador combinando dificultad (`1` a `6`) × modalidad (`Cuatrimestre = 1`, `Libre = 2`, `Verano = 3`) para clasificar la cursada desde *Fácil* hasta *Extrema*.

---

## 👥 Sprint 4: Comunidad, Amigos y Gamificación
**Objetivo:** Incorporar funciones sociales entre alumnos y completar el sistema de reputación y ranking sobre los exámenes/guías ya existentes.

* **Backend:**
  - Sistema de amistad simple: enviar, aceptar y rechazar solicitudes de amistad entre estudiantes (`@alumno.unlam.edu.ar`).
  - Privacidad y vista compartida: permitir ver materias en curso o progreso compartido únicamente entre amigos aceptados.
  - Consolidación del sistema de reputación y ranking/leaderboard de colaboradores (por apuntes, guías, exámenes y práctica completada).
* **Frontend:**
  - Buscador de compañeros, gestión de solicitudes de amistad y vista de progreso compartido con amigos.
  - Sección de Ranking de colaboradores en la plataforma.

---

## 🤖 Sprint 5: Generación de Parciales Simulados con IA (Gemini)
**Objetivo:** Permitir generar parciales de práctica personalizados usando Gemini a partir de los temas o apuntes de una materia, con protección estricta de cuota y estabilidad.

* **Backend:**
  - Integración con Gemini API para generar exámenes compatibles con el formato canónico (`ExamJson`).
  - Rate limiting y cuota estricta por usuario y por día (ej. límite diario de generaciones y tope global) para evitar agotamiento de tokens o abusos.
  - Manejo resiliente de fallos/cuota agotada: degradación elegante con mensajes claros sin afectar el funcionamiento del resto de la aplicación.
* **Frontend:**
  - Asistente para generar un parcial simulado eligiendo materia, unidades/temas y cantidad de preguntas.
  - Indicador de cuota diaria disponible y manejo claro si el servicio de IA alcanza su límite temporal.

---

## 💬 Sprint 6: Foro de Consultas y Tablón de Novedades
**Objetivo:** Habilitar espacios de consulta por materia y un canal simple de anuncios administrativos.

* **Backend:**
  - Foro por materia/unidad (`Post` y `Comment`) con posibilidad de marcar respuesta como "Solución Correcta" (+5 reputación).
  - Módulo simple de noticias/anuncios administrado por `Admin` para comunicar fechas importantes o novedades de la plataforma.
* **Frontend:**
  - Interfaz de foro con hilos, respuestas y buscador global de apuntes, guías y consultas.
  - Bloque simple de novedades/avisos en el inicio.