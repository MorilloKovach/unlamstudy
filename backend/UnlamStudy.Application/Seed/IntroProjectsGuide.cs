namespace UnlamStudy.Application.Seed;

/// <summary>
/// Guía de estudio de ejemplo para la materia "Introducción a los Proyectos Informáticos".
/// Es la forma canónica que acepta el importador: 8 temas con lectura, Verdadero/Falso
/// y Multiple Choice, cada pregunta con su explicación.
/// </summary>
public static class IntroProjectsGuide
{
    /// <summary>Código de la materia de primer año.</summary>
    public const string SubjectCode = "03632";

    /// <summary>Nombre de la materia de primer año.</summary>
    public const string SubjectName = "Introducción a los Proyectos Informáticos";

    public static string JsonDocument => Document;

    private const string Document = """
    {
      "titulo": "Resumen integrador — Introducción a los Proyectos Informáticos",
      "descripcion": "Resumen completo dividido en 8 temas. Por cada tema: leé el repaso, resolvé la ronda de Verdadero/Falso y después la de Multiple Choice. Cada respuesta trae su explicación.",
      "temas": [
        {
          "numero": 1,
          "titulo": "Clasificación de Organizaciones y Sociedades Comerciales",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Clasificación según la finalidad" },
            { "tipo": "parrafo", "texto": "Las organizaciones se clasifican primariamente en función de su objetivo socioeconómico en dos grandes categorías: organizaciones con fines de lucro y organizaciones sin fines de lucro." },
            { "tipo": "parrafo", "texto": "Las organizaciones con fines de lucro, denominadas genéricamente empresas, tienen como propósito fundamental la generación de utilidades económicas distribuibles entre sus socios o accionistas a través de la producción o comercialización de bienes y servicios." },
            { "tipo": "parrafo", "texto": "Las organizaciones sin fines de lucro dirigen sus operaciones a la consecución de objetivos sociales, culturales, educativos, asistenciales o estatales. Los excedentes financieros que eventualmente generen no se reparten entre sus miembros, sino que se reinvierten íntegramente en el desarrollo de sus actividades institucionales. En este grupo se encuadran el Estado, las organizaciones no gubernamentales, las fundaciones, las asociaciones civiles y las cooperativas." },
            { "tipo": "subtitulo", "texto": "Clasificación según la actividad económica" },
            { "tipo": "parrafo", "texto": "Las empresas industriales o manufactureras pertenecen al sector secundario y se caracterizan por la transformación física o química de insumos y materias primas para la obtención de bienes elaborados o semielaborados." },
            { "tipo": "parrafo", "texto": "Las empresas comerciales integran el sector terciario y se dedican a la compra y venta de bienes terminados, actuando como intermediarios entre los productores y los consumidores finales sin alterar la sustancia del producto." },
            { "tipo": "parrafo", "texto": "Las empresas de servicios y tecnologías de la información prestan prestaciones intangibles destinadas a satisfacer necesidades específicas del mercado, abarcando desde la logística y el transporte hasta el desarrollo de software y servicios en la nube." },
            { "tipo": "parrafo", "texto": "Las empresas extractivas o agropecuarias operan dentro del sector primario mediante la explotación directa de recursos naturales renovables y no renovables sin un proceso de transformación complejo." },
            { "tipo": "subtitulo", "texto": "Clasificación según el origen y la nacionalidad del capital" },
            { "tipo": "parrafo", "texto": "Según la propiedad del capital social, las organizaciones pueden ser privadas, públicas o mixtas. En las privadas, la totalidad de los aportes proviene de personas físicas o jurídicas particulares; en las públicas o estatales, la titularidad del capital pertenece de forma exclusiva al Estado en cualquiera de sus niveles jurisdiccionales." },
            { "tipo": "parrafo", "texto": "Las sociedades de economía mixta combinan capital privado y estatal. Cuando la participación del Estado supera el 50% del capital social existe participación estatal mayoritaria, lo que le otorga la potestad de administración y fiscalización; si la tenencia accionaria pública es inferior a ese porcentaje, se trata de una participación estatal minoritaria." },
            { "tipo": "parrafo", "texto": "Respecto a la nacionalidad del capital, son empresas nacionales aquellas cuyo capital constitutivo fue aportado u obtenido dentro del territorio del país de radicación, con independencia de la nacionalidad de los inversores. Las empresas extranjeras son aquellas cuyos aportes de capital provienen directamente del exterior." },
            { "tipo": "subtitulo", "texto": "Clasificación según el tamaño y la magnitud" },
            { "tipo": "parrafo", "texto": "La dimensión organizacional se determina a partir de parámetros operativos como la dotación de personal y los niveles de facturación anual. Las pequeñas empresas tienen estructuras sencillas y dotaciones que habitualmente no superan los cuarenta trabajadores. Las medianas presentan mayor especialización departamental y nóminas que oscilan formalmente entre cuarenta y doscientos empleados según los límites normativos del sector. Las grandes superan ampliamente dichos umbrales, operando con estructuras jerárquicas complejas y elevados volúmenes de producción y venta." },
            { "tipo": "subtitulo", "texto": "Tipicidad jurídica y sociedades comerciales" },
            { "tipo": "parrafo", "texto": "La Ley de Sociedades Comerciales (Ley 19.550) regula las formas jurídicas que adoptan dos o más personas al realizar aportes para la producción o intercambio de bienes y servicios. Las figuras más representativas son:" },
            { "tipo": "lista", "items": [
              "S.R.L.: figura de carácter mixto cuyo capital social se divide estrictamente en cuotapartes de igual valor. La responsabilidad de los socios se limita al capital suscripto y la normativa fija un límite máximo de cincuenta socios.",
              "S.A.: sociedad predominantemente de capitales cuyo capital se representa en acciones libremente transmisibles. La responsabilidad de cada accionista se limita exclusivamente a las acciones integradas.",
              "Sociedades colectivas: sociedades de personas en las cuales la responsabilidad de los socios es ilimitada, solidaria y subsidiaria frente a las obligaciones sociales contraídas por la entidad.",
              "U.T.E.: no constituye una sociedad comercial ni posee personería jurídica propia; es un contrato de colaboración empresarial temporario entre dos o más entidades para la ejecución conjunta de una obra o servicio específico."
            ] }
          ],
          "verdadero_falso": [
            {
              "enunciado": "Las organizaciones sin fines de lucro reparten sus excedentes financieros entre sus miembros.",
              "respuesta": false,
              "explicacion": "Los excedentes de las organizaciones sin fines de lucro no se reparten: se reinvierten íntegramente en el desarrollo de sus actividades institucionales."
            },
            {
              "enunciado": "Las empresas industriales o manufactureras integran el sector primario y no transforman materias primas.",
              "respuesta": false,
              "explicacion": "Las industriales o manufactureras pertenecen al sector secundario y se caracterizan justamente por la transformación física o química de insumos y materias primas."
            },
            {
              "enunciado": "Las empresas extractivas o agropecuarias operan en el sector primario mediante la explotación directa de recursos naturales, sin un proceso de transformación complejo.",
              "respuesta": true,
              "explicacion": "Correcto: su actividad es la explotación directa de recursos naturales renovables y no renovables dentro del sector primario."
            },
            {
              "enunciado": "Si el Estado posee más del 50% del capital de una sociedad de economía mixta, la entidad tiene participación estatal mayoritaria con potestad de administración y fiscalización.",
              "respuesta": true,
              "explicacion": "Correcto: superar el 50% del capital social otorga la participación estatal mayoritaria y, con ella, la administración y fiscalización de la entidad."
            },
            {
              "enunciado": "Para que una empresa sea considerada nacional, los inversionistas deben tener la nacionalidad del país de radicación.",
              "respuesta": false,
              "explicacion": "El criterio es dónde se aporta u obtiene el capital: es nacional la empresa cuyo capital constitutivo proviene del territorio del país de radicación, con independencia de la nacionalidad de los inversores."
            },
            {
              "enunciado": "La Unión Transitoria de Empresas (U.T.E.) es una sociedad comercial con personería jurídica propia.",
              "respuesta": false,
              "explicacion": "La U.T.E. no es una sociedad comercial ni posee personería jurídica: es un contrato de colaboración empresarial temporario entre dos o más entidades para una obra o servicio específico."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Qué caracteriza a las empresas industriales o manufactureras?",
              "opciones": [
                "Pertenecen al sector primario y explotan recursos naturales sin transformación.",
                "Pertenecen al sector secundario y transforman física o químicamente insumos y materias primas.",
                "Pertenecen al sector terciario y solo compran y venden bienes terminados.",
                "Prestan únicamente servicios intangibles, como el desarrollo de software."
              ],
              "respuesta": "Pertenecen al sector secundario y transforman física o químicamente insumos y materias primas.",
              "explicacion": "La industria o manufactura es la actividad típica del sector secundario: transforma insumos y materias primas en bienes elaborados o semielaborados."
            },
            {
              "enunciado": "¿Cuál de estas características corresponde a la Sociedad de Responsabilidad Limitada (S.R.L.)?",
              "opciones": [
                "Su capital se representa en acciones libremente transmisibles.",
                "Su capital se divide en cuotapartes de igual valor, con responsabilidad limitada al capital suscripto y un máximo de cincuenta socios.",
                "La responsabilidad de los socios es ilimitada, solidaria y subsidiaria.",
                "No constituye una sociedad y carece de personería jurídica."
              ],
              "respuesta": "Su capital se divide en cuotapartes de igual valor, con responsabilidad limitada al capital suscripto y un máximo de cincuenta socios.",
              "explicacion": "La S.R.L. es una figura mixta: cuotapartes de igual valor, responsabilidad limitada al capital suscripto y tope de cincuenta socios. Las acciones libremente transmisibles son propias de la S.A."
            },
            {
              "enunciado": "¿Cuál de las siguientes organizaciones NO se encuadra típicamente entre las organizaciones sin fines de lucro?",
              "opciones": [
                "Una fundación.",
                "Una cooperativa.",
                "Una sociedad anónima.",
                "Una asociación civil."
              ],
              "respuesta": "Una sociedad anónima.",
              "explicacion": "La S.A. es una sociedad comercial con fines de lucro. En las sin fines de lucro se encuadran el Estado, las ONG, las fundaciones, las asociaciones civiles y las cooperativas."
            },
            {
              "enunciado": "En una sociedad de economía mixta donde la participación del Estado es inferior al 50% del capital social, se trata de una:",
              "opciones": [
                "Participación estatal mayoritaria.",
                "Participación estatal minoritaria.",
                "Empresa pública exclusiva del Estado.",
                "Cooperativa de capital privado."
              ],
              "respuesta": "Participación estatal minoritaria.",
              "explicacion": "La participación estatal mayoritaria requiere superar el 50% del capital social; por debajo de ese porcentaje la tenencia pública es minoritaria."
            },
            {
              "enunciado": "¿Cuál de estas afirmaciones sobre la Unión Transitoria de Empresas (U.T.E.) es correcta?",
              "opciones": [
                "Es una sociedad anónima con acciones transmisibles.",
                "Es una sociedad de personas con responsabilidad ilimitada.",
                "Es un contrato de colaboración empresarial temporario entre dos o más entidades, sin personería jurídica propia.",
                "Es una sociedad que solo puede constituirse con el Estado como socio."
              ],
              "respuesta": "Es un contrato de colaboración empresarial temporario entre dos o más entidades, sin personería jurídica propia.",
              "explicacion": "La U.T.E. no es sociedad comercial ni tiene personería jurídica: es un contrato temporario para ejecutar en conjunto una obra o servicio específico."
            },
            {
              "enunciado": "Una empresa que supera ampliamente los doscientos empleados, con estructuras jerárquicas complejas y elevados volúmenes de producción y venta, se clasifica como:",
              "opciones": [
                "Pequeña empresa.",
                "Mediana empresa.",
                "Gran empresa.",
                "Microemprendimiento."
              ],
              "respuesta": "Gran empresa.",
              "explicacion": "Las medianas oscilan formalmente entre 40 y 200 empleados; superar ampliamente ese umbral con estructuras complejas corresponde a una gran empresa."
            }
          ]
        },
        {
          "numero": 2,
          "titulo": "Estructura Organizacional, Modelo de Mintzberg y Tipos de Estructuras",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Concepto de estructura y organigrama" },
            { "tipo": "parrafo", "texto": "La estructura organizacional es el marco formal que define cómo se dividen, agrupan y coordinan las tareas dentro de una empresa. Henry Mintzberg la define como la suma de los medios utilizados para dividir el trabajo en tareas distintas y lograr la coordinación posterior entre ellas." },
            { "tipo": "parrafo", "texto": "Esta arquitectura formal se gráfica mediante el organigrama, que es la representación visual de la jerarquía, las líneas de autoridad y las relaciones de dependencia. Mientras que la organización formal establece pautas escritas, manuales y cadenas de mando oficiales, paralelamente surge la organización informal: la red espontánea de relaciones sociales entre los empleados que alivia las rigideces formales y facilita la comunicación interna." },
            { "tipo": "subtitulo", "texto": "Las cinco partes básicas de la organización según Mintzberg" },
            { "tipo": "parrafo", "texto": "La Cumbre Estratégica se ubica en la cúspide jerárquica y abarca a la alta gerencia, los directores y los socios fundadores. Su función es asegurar el cumplimiento de la visión global, la fijación de objetivos a largo plazo y la relación con el entorno." },
            { "tipo": "parrafo", "texto": "La Línea Media está formada por la cadena de gerentes y supervisores que unen directamente a la cumbre estratégica con la base operativa. Ejerce la autoridad formal y supervisa el trabajo diario." },
            { "tipo": "parrafo", "texto": "El Núcleo Operativo abarca a los empleados y operarios que realizan el trabajo básico de producción de bienes o prestación de servicios, asegurando los insumos y ejecutando la operación principal." },
            { "tipo": "parrafo", "texto": "La Tecnoestructura está integrada por analistas y especialistas ubicados fuera de la corriente operativa directa. Su función es diseñar, planificar y estandarizar los procesos de trabajo, las normas y las calificaciones del personal." },
            { "tipo": "parrafo", "texto": "El Staff de Apoyo comprende unidades especializadas que prestan servicios indirectos pero necesarios para el funcionamiento global de la firma, tales como asesoría legal, auditoría, seguridad y mantenimiento." },
            { "tipo": "subtitulo", "texto": "Cadenas de mando y tipos de autoridad" },
            { "tipo": "parrafo", "texto": "Dentro del organigrama conviven dos tipos principales de autoridad. La Autoridad de Línea es la facultad directa y jerárquica que posee un jefe para dar órdenes y dirigir el trabajo de sus subordinados a lo largo de la cadena de mando. La Autoridad de Staff o Asesora es una potestad técnica y consultiva ejercida por especialistas para apoyar, asesorar o recomendar acciones a los gerentes de línea, sin poseer mando directo sobre la estructura operativa." },
            { "tipo": "parrafo", "texto": "El principio clásico de Unidad de Mando establece que cada empleado debe recibir órdenes de un único superior. Sin embargo, en estructuras contemporáneas como la Matricial este principio se flexibiliza al establecerse una cadena de mando dual, donde el trabajador le reporta simultáneamente a un gerente funcional y a un gerente de proyecto." },
            { "tipo": "subtitulo", "texto": "Configuraciones estructurales y modelos de organización" },
            { "tipo": "parrafo", "texto": "Mintzberg identifica diversas formas estructurales según cuál sea la parte de la organización que ejerce mayor predominio. La Estructura Simple carece de tecnoestructura desarrollada y tiene un staff reducido; su coordinación se logra por la supervisión directa del dueño o director general, centralizado en la cumbre estratégica, y es típica de pequeñas pymes o empresas jóvenes." },
            { "tipo": "parrafo", "texto": "La Burocracia Mecánica se basa en la estandarización de los procesos de trabajo, por lo que la tecnoestructura es su parte clave. Presenta alta especialización, reglas rígidas y obsesión por el control de tareas rutinarias, como en las plantas industriales." },
            { "tipo": "parrafo", "texto": "La Burocracia Profesional fundamenta su coordinación en la estandarización de destrezas o habilidades, dando máxima autonomía a los profesionales del núcleo operativo. Es representativa de hospitales, universidades y estudios jurídicos." },
            { "tipo": "parrafo", "texto": "La Forma Divisional se estructura sobre la diversidad de mercados o productos, otorgando elevada autonomía operativa a cada división bajo el control de rendimientos financieros de la casa matriz." },
            { "tipo": "parrafo", "texto": "La Adhocracia es la configuración más flexible y orgánica. Reúne a expertos en equipos de proyectos multidisciplinarios donde predomina el ajuste mutuo y el staff de apoyo, resultando ideal para entornos complejos e innovadores como agencias de desarrollo o consultorías." }
          ],
          "verdadero_falso": [
            {
              "enunciado": "El organigrama es la representación visual de la jerarquía, las líneas de autoridad y las relaciones de dependencia.",
              "respuesta": true,
              "explicacion": "Correcto: el organigrama gráfica la arquitectura formal de la organización."
            },
            {
              "enunciado": "La organización informal es el conjunto de pautas escritas, manuales y cadenas de mando oficiales de la empresa.",
              "respuesta": false,
              "explicacion": "Eso describe a la organización formal. La informal es la red espontánea de relaciones sociales entre los empleados, que alivia las rigideces formales y facilita la comunicación interna."
            },
            {
              "enunciado": "La tecnoestructura está integrada por analistas que diseñan y estandarizan procesos de trabajo, normas y calificaciones, ubicados fuera de la corriente operativa directa.",
              "respuesta": true,
              "explicacion": "Correcto: su función es diseñar, planificar y estandarizar, sin ejecutar la operación principal."
            },
            {
              "enunciado": "La autoridad de staff posee mando directo sobre la estructura operativa.",
              "respuesta": false,
              "explicacion": "La autoridad de staff o asesora es técnica y consultiva: apoya y recomienda, pero no manda. El mando directo corresponde a la autoridad de línea."
            },
            {
              "enunciado": "En la estructura matricial, el trabajador reporta simultáneamente a un gerente funcional y a un gerente de proyecto, flexibilizando la unidad de mando.",
              "respuesta": true,
              "explicacion": "Correcto: la matricial establece una cadena de mando dual, excepción al principio clásico de unidad de mando."
            },
            {
              "enunciado": "La estructura simple se caracteriza por una tecnoestructura altamente desarrollada.",
              "respuesta": false,
              "explicacion": "Al contrario: la estructura simple carece de tecnoestructura desarrollada y de staff amplio; se coordina por supervisión directa del dueño o director general."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Qué parte de la organización, según Mintzberg, diseña y estandariza los procesos de trabajo, las normas y las calificaciones del personal?",
              "opciones": [
                "La cumbre estratégica.",
                "La línea media.",
                "La tecnoestructura.",
                "El núcleo operativo."
              ],
              "respuesta": "La tecnoestructura.",
              "explicacion": "La tecnoestructura agrupa a los analistas que diseñan, planifican y estandarizan, ubicados fuera de la corriente operativa directa."
            },
            {
              "enunciado": "¿Cuál es la función principal de la cumbre estratégica?",
              "opciones": [
                "Ejecutar la operación principal de producción o servicio.",
                "Asegurar la visión global, fijar objetivos a largo plazo y relacionarse con el entorno.",
                "Supervisar el trabajo diario de los operarios.",
                "Brindar servicios indirectos como auditoría y mantenimiento."
              ],
              "respuesta": "Asegurar la visión global, fijar objetivos a largo plazo y relacionarse con el entorno.",
              "explicacion": "La cumbre estratégica es la alta gerencia, directores y socios fundadores: define la visión y la relación con el entorno. La operación la ejecuta el núcleo operativo."
            },
            {
              "enunciado": "¿Qué configuración estructural se basa en la estandarización de los procesos de trabajo y tiene a la tecnoestructura como parte clave?",
              "opciones": [
                "La estructura simple.",
                "La adhocracia.",
                "La burocracia mecánica.",
                "La forma divisional."
              ],
              "respuesta": "La burocracia mecánica.",
              "explicacion": "La burocracia mecánica estandariza los procesos de trabajo, con alta especialización, reglas rígidas y la tecnoestructura como parte clave, como en las plantas industriales."
            },
            {
              "enunciado": "Los hospitales, las universidades y los estudios jurídicos son ejemplos típicos de:",
              "opciones": [
                "Burocracia profesional.",
                "Burocracia mecánica.",
                "Adhocracia.",
                "Estructura simple."
              ],
              "respuesta": "Burocracia profesional.",
              "explicacion": "La burocracia profesional coordina mediante la estandarización de destrezas y da máxima autonomía a los profesionales del núcleo operativo."
            },
            {
              "enunciado": "¿Sobre qué se estructura la forma divisional?",
              "opciones": [
                "La estandarización de destrezas de los profesionales.",
                "La diversidad de mercados o productos, con autonomía operativa de cada división y control financiero de la casa matriz.",
                "La supervisión directa del dueño.",
                "El ajuste mutuo en equipos de proyectos multidisciplinarios."
              ],
              "respuesta": "La diversidad de mercados o productos, con autonomía operativa de cada división y control financiero de la casa matriz.",
              "explicacion": "La forma divisional otorga autonomía operativa a las divisiones según mercados o productos, y la casa matriz controla los rendimientos financieros."
            },
            {
              "enunciado": "¿Cuál es la configuración más flexible y orgánica, que reúne expertos en equipos multidisciplinarios donde predomina el ajuste mutuo?",
              "opciones": [
                "La burocracia mecánica.",
                "La estructura simple.",
                "La adhocracia.",
                "La forma divisional."
              ],
              "respuesta": "La adhocracia.",
              "explicacion": "La adhocracia es la configuración más flexible y orgánica, ideal para entornos complejos e innovadores como agencias de desarrollo o consultorías."
            }
          ]
        },
        {
          "numero": 3,
          "titulo": "Cadena de Valor de Porter y Gestión por Procesos",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Cadena de valor de Porter y actividades primarias" },
            { "tipo": "parrafo", "texto": "La Cadena de Valor es una herramienta de análisis estratégico desarrollada por Michael Porter que permite descomponer a la organización en sus actividades individuales para comprender el comportamiento de los costos y las fuentes de diferenciación competitiva. El objetivo final es generar un margen positivo: la diferencia entre el valor total que los clientes están dispuestos a pagar por el producto o servicio y los costos totales incurridos en ejecutar todas las actividades." },
            { "tipo": "parrafo", "texto": "Las actividades se dividen en dos grandes grupos: primarias y de apoyo. Las Actividades Primarias están directamente implicadas en la creación física del producto, su venta, la entrega al comprador y la asistencia posterior. Se estructuran en cinco bloques consecutivos:" },
            { "tipo": "lista", "items": [
              "Logística de Entrada: recepción, almacenamiento y control de inventarios de insumos.",
              "Operaciones: transformación de las materias primas o entradas en el producto final.",
              "Logística de Salida: almacenamiento de productos terminados y distribución física hacia los clientes.",
              "Mercadotecnia y Ventas: medios para que los compradores conozcan y adquieran el producto.",
              "Servicios de Postventa: mantenimiento, soporte técnico o garantías para potenciar o mantener el valor del bien."
            ] },
            { "tipo": "subtitulo", "texto": "Actividades de apoyo o soporte" },
            { "tipo": "parrafo", "texto": "Las Actividades de Apoyo sustentan a las actividades primarias proporcionando insumos, tecnología, recursos humanos y funciones administrativas en toda la empresa. Porter identifica cuatro categorías principales:" },
            { "tipo": "lista", "items": [
              "Infraestructura de la Organización: administración general, planificación estratégica, finanzas, contabilidad y área legal. A diferencia de las otras actividades de apoyo, da soporte a toda la cadena de valor completa y no a áreas aisladas.",
              "Gestión de Recursos Humanos: reclutamiento, contratación, capacitación, desarrollo y compensación del personal en todos los niveles.",
              "Desarrollo Tecnológico: investigación y desarrollo, diseño de productos, automatización de procesos, sistemas de información y mejora continua del equipamiento.",
              "Adquisiciones o Compras: adquisición de insumos, materiales, suministros y maquinaria, optimizando costo y calidad con los proveedores."
            ] },
            { "tipo": "subtitulo", "texto": "Gestión funcional tradicional frente a gestión por procesos" },
            { "tipo": "parrafo", "texto": "La administración tradicional organiza a la empresa de manera vertical en departamentos o silos funcionales rígidos, donde cada área se enfoca únicamente en cumplir sus propios objetivos internos. Este esquema suele generar problemas de comunicación interdepartamental, burocracia y pérdida de vista de las necesidades reales del cliente final." },
            { "tipo": "parrafo", "texto": "En contraste, la Gestión por Procesos adopta un enfoque horizontal centrado en el cliente interno y externo. Los límites departamentales se vuelven permeables para permitir que el trabajo fluya de manera continua a través de diferentes sectores. Su propósito es optimizar la secuencia completa de actividades agregando valor en cada etapa y eliminando desperdicios." },
            { "tipo": "subtitulo", "texto": "Clasificación de procesos y diferencia con procedimientos" },
            { "tipo": "parrafo", "texto": "Un proceso se define como una secuencia organizada de actividades interrelacionadas que transforma insumos o entradas en salidas o resultados específicos que generan valor para un cliente. Es fundamental diferenciarlo del procedimiento: el proceso define qué se hace y qué resultado se busca, mientras que el procedimiento especifica el cómo detallado, paso a paso y por escrito, para ejecutar una tarea determinada." },
            { "tipo": "parrafo", "texto": "Dentro de la gestión por procesos, las actividades organizacionales se clasifican en tres categorías jerárquicas:" },
            { "tipo": "lista", "items": [
              "Procesos Estratégicos: diseñados por la alta dirección para definir las políticas, objetivos globales, visión institucional y asignación de recursos a largo plazo.",
              "Procesos Clave (también llamados operativos o misionarios): directamente vinculados con la misión de la empresa y con la satisfacción del cliente final; constituyen el núcleo operativo de la cadena de valor.",
              "Procesos de Apoyo o Soporte: brindan los recursos, herramientas e infraestructura necesarios para que los procesos clave se ejecuten sin interrupciones, como el soporte informático o la gestión de compras."
            ] }
          ],
          "verdadero_falso": [
            {
              "enunciado": "El margen de la cadena de valor es la diferencia entre el valor total que los clientes están dispuestos a pagar y los costos totales de ejecutar todas las actividades.",
              "respuesta": true,
              "explicacion": "Correcto: el objetivo final de la cadena de valor es generar un margen positivo con esa diferencia."
            },
            {
              "enunciado": "La logística de salida se ocupa de la recepción y el almacenamiento de los insumos.",
              "respuesta": false,
              "explicacion": "Eso corresponde a la logística de entrada. La logística de salida gestiona el almacenamiento de productos terminados y su distribución física hacia los clientes."
            },
            {
              "enunciado": "La infraestructura de la organización es la actividad de apoyo que da soporte a toda la cadena de valor completa, y no a áreas aisladas.",
              "respuesta": true,
              "explicacion": "Correcto: administración general, planificación, finanzas, contabilidad y legales sostienen a la cadena entera, a diferencia de las otras actividades de apoyo."
            },
            {
              "enunciado": "Las adquisiciones comprenden la compra de insumos, materiales, suministros y maquinaria, optimizando costo y calidad con los proveedores.",
              "respuesta": true,
              "explicacion": "Correcto: esa es la función de las adquisiciones o compras dentro de las actividades de apoyo."
            },
            {
              "enunciado": "La gestión funcional tradicional organiza el trabajo de forma horizontal, con límites permeables entre sectores.",
              "respuesta": false,
              "explicacion": "La tradicional organiza de manera vertical en departamentos o silos rígidos. El enfoque horizontal y con límites permeables es el de la gestión por procesos."
            },
            {
              "enunciado": "El procedimiento define qué se hace y qué resultado se busca, mientras que el proceso detalla el cómo paso a paso.",
              "respuesta": false,
              "explicacion": "Están invertidos: el proceso define el qué y el resultado buscado; el procedimiento especifica el cómo detallado, paso a paso y por escrito."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Cuál de las siguientes es una actividad primaria de la cadena de valor de Porter?",
              "opciones": [
                "Gestión de recursos humanos.",
                "Adquisiciones o compras.",
                "Operaciones.",
                "Desarrollo tecnológico."
              ],
              "respuesta": "Operaciones.",
              "explicacion": "Operaciones transforma las materias primas en el producto final y es una de las cinco actividades primarias. Las otras tres opciones son actividades de apoyo."
            },
            {
              "enunciado": "¿Cuál es el objetivo final de la cadena de valor?",
              "opciones": [
                "Eliminar la tecnoestructura de la organización.",
                "Generar un margen positivo entre el valor percibido por el cliente y los costos totales.",
                "Estandarizar las destrezas de los profesionales.",
                "Reducir la cantidad de proveedores de la empresa."
              ],
              "respuesta": "Generar un margen positivo entre el valor percibido por el cliente y los costos totales.",
              "explicacion": "La cadena de valor busca comprender costos y fuentes de diferenciación para obtener un margen positivo."
            },
            {
              "enunciado": "¿Qué tipo de proceso define las políticas, los objetivos globales, la visión institucional y la asignación de recursos a largo plazo?",
              "opciones": [
                "Los procesos clave.",
                "Los procesos de apoyo.",
                "Los procesos estratégicos.",
                "Los procedimientos operativos."
              ],
              "respuesta": "Los procesos estratégicos.",
              "explicacion": "Los procesos estratégicos son diseñados por la alta dirección para fijar el rumbo de largo plazo de la organización."
            },
            {
              "enunciado": "¿Qué caracteriza a los procesos clave (operativos o misionarios)?",
              "opciones": [
                "Brindan infraestructura y herramientas a los demás procesos.",
                "Definen la visión institucional y las políticas generales.",
                "Están directamente vinculados con la misión y afectan la satisfacción del cliente final.",
                "Son procedimientos administrativos de largo plazo."
              ],
              "respuesta": "Están directamente vinculados con la misión y afectan la satisfacción del cliente final.",
              "explicacion": "Los procesos clave constituyen el núcleo operativo de la cadena de valor: son los que impactan directamente en el cliente."
            },
            {
              "enunciado": "¿Cuál es la diferencia entre proceso y procedimiento?",
              "opciones": [
                "El proceso detalla el cómo paso a paso y el procedimiento define el qué.",
                "Son sinónimos intercambiables.",
                "El proceso define qué se hace y qué resultado se busca; el procedimiento especifica el cómo detallado y por escrito.",
                "El proceso solo aplica a la industria y el procedimiento a los servicios."
              ],
              "respuesta": "El proceso define qué se hace y qué resultado se busca; el procedimiento especifica el cómo detallado y por escrito.",
              "explicacion": "El proceso apunta al resultado y al valor para el cliente; el procedimiento es la receta escrita paso a paso para ejecutar una tarea."
            },
            {
              "enunciado": "¿Cuál de estas afirmaciones describe la gestión por procesos?",
              "opciones": [
                "Es un enfoque vertical donde cada área cumple solo sus objetivos internos.",
                "Es un enfoque horizontal centrado en el cliente, con límites permeables entre sectores y eliminación de desperdicios.",
                "Prioriza la burocracia y la comunicación interdepartamental formal.",
                "Solo se aplica a empresas industriales del sector secundario."
              ],
              "respuesta": "Es un enfoque horizontal centrado en el cliente, con límites permeables entre sectores y eliminación de desperdicios.",
              "explicacion": "La gestión por procesos busca que el trabajo fluya de forma continua agregando valor en cada etapa, a diferencia de los silos funcionales verticales."
            }
          ]
        },
        {
          "numero": 4,
          "titulo": "Organizaciones Ágiles y Planeación Estratégica en Entornos VUCA",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Entorno VUCA y planeación estratégica tradicional" },
            { "tipo": "parrafo", "texto": "La planeación estratégica tradicional se diseñó para entornos relativamente estables y predecibles, donde las empresas podían proyectar planes rígidos a cinco o diez años. Sin embargo, el contexto contemporáneo se define como un entorno VUCA, acrónimo en inglés para Volatilidad, Incertidumbre, Complejidad y Ambigüedad." },
            { "tipo": "lista", "items": [
              "Volatilidad: la velocidad y magnitud de los cambios en el mercado.",
              "Incertidumbre: la imposibilidad de predecir el futuro basándose en datos del pasado.",
              "Complejidad: las múltiples variables e interconexiones globales que afectan a las empresas.",
              "Ambigüedad: la falta de claridad en la interpretación de los eventos y señales del entorno."
            ] },
            { "tipo": "parrafo", "texto": "En este escenario, las planificaciones estáticas pierden validez rápidamente y exigen que las organizaciones desarrollen capacidad de anticipación y respuesta dinámica." },
            { "tipo": "subtitulo", "texto": "El paradigma de las organizaciones ágiles" },
            { "tipo": "parrafo", "texto": "Frente a la rigidez de las estructuras burocráticas tradicionales que operaban como máquinas previsibles pero lentas, las organizaciones ágiles se conciben como organismos vivos. Este paradigma combina un núcleo estable de dirección estratégica con una capacidad operativa altamente flexible para adaptarse a las disrupciones tecnológicas y de mercado." },
            { "tipo": "parrafo", "texto": "En lugar de depender de cadenas de mando verticales y lentas decisiones jerárquicas, la agilidad distribuye la autonomía en redes de equipos multidisciplinarios autoorganizados. Estos equipos asumen la responsabilidad directa sobre proyectos o productos concretos, reduciendo drásticamente los tiempos de respuesta y acelerando la puesta en mercado de nuevas soluciones." },
            { "tipo": "subtitulo", "texto": "Los cinco pilares de la organización ágil" },
            { "tipo": "lista", "items": [
              "Estrella Polar (North Star): una visión y propósito estratégicos compartidos que guían e integran el esfuerzo de toda la organización hacia la creación de valor para los clientes.",
              "Red de Equipos Empoderados: estructura plana y con roles definidos, donde la autoridad de decisión se delega a quienes están más cerca de la ejecución y del cliente.",
              "Ciclos de Decisión e Iteración Rápida: trabajo en períodos cortos, probando, evaluando y ajustando el producto o servicio continuamente según la retroalimentación real del usuario.",
              "Modelo de Personas Centrado en el Humano: cultura de aprendizaje continuo y colaboración, con liderazgo orientador en lugar de control punitivo.",
              "Tecnología de Última Generación: automatiza procesos rutinarios y provee infraestructura flexible para soportar cambios ágiles en los productos."
            ] },
            { "tipo": "subtitulo", "texto": "Cisnes negros y adaptabilidad organizacional" },
            { "tipo": "parrafo", "texto": "El concepto de Cisne Negro describe eventos altamente improbables, impredecibles y de impacto masivo en la economía o la sociedad, como crisis financieras globales o pandemias. Las organizaciones tradicionales mecanicistas suelen colapsar ante la llegada de un cisne negro debido a su rigidez estructural. En cambio, las organizaciones ágiles basan su resiliencia en la capacidad de reconfigurar rápidamente sus procesos, reasignar recursos y adaptar su portafolio de servicios en tiempo real, transformando la disrupción externa en una oportunidad de crecimiento." }
          ],
          "verdadero_falso": [
            {
              "enunciado": "En un entorno VUCA, las planificaciones rígidas a cinco o diez años mantienen plena validez.",
              "respuesta": false,
              "explicacion": "En entornos VUCA las planificaciones estáticas pierden validez rápidamente: se necesita capacidad de anticipación y respuesta dinámica."
            },
            {
              "enunciado": "La incertidumbre del acrónimo VUCA refleja la imposibilidad de predecir el futuro basándose en datos del pasado.",
              "respuesta": true,
              "explicacion": "Correcto: la incertidumbre es una de las cuatro dimensiones del VUCA junto con volatilidad, complejidad y ambigüedad."
            },
            {
              "enunciado": "La complejidad del entorno VUCA surge de las múltiples variables e interconexiones globales que afectan a las empresas.",
              "respuesta": true,
              "explicacion": "Correcto: la interconexión global multiplica las variables en juego."
            },
            {
              "enunciado": "Las organizaciones ágiles se conciben como máquinas previsibles que dependen de cadenas de mando verticales.",
              "respuesta": false,
              "explicacion": "Las ágiles se conciben como organismos vivos: combinan un núcleo estable de dirección con redes de equipos autoorganizados en lugar de cadenas verticales lentas."
            },
            {
              "enunciado": "Un cisne negro es un evento altamente improbable, impredecible y de impacto masivo en la economía o la sociedad.",
              "respuesta": true,
              "explicacion": "Correcto: crisis financieras globales o pandemias son ejemplos típicos de cisnes negros."
            },
            {
              "enunciado": "Según el modelo ágil, las decisiones deben concentrarse en la cúpula jerárquica para reducir riesgos.",
              "respuesta": false,
              "explicacion": "La agilidad delega la autoridad de decisión en quienes están más cerca de la ejecución y del cliente, distribuyendo la autonomía en redes de equipos."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Qué significa el acrónimo VUCA?",
              "opciones": [
                "Valor, Utilidad, Control y Agilidad.",
                "Volatilidad, Incertidumbre, Complejidad y Ambigüedad.",
                "Volumen, Urgencia, Cambio y Adaptación.",
                "Visión, Unidad, Colaboración y Autonomía."
              ],
              "respuesta": "Volatilidad, Incertidumbre, Complejidad y Ambigüedad.",
              "explicacion": "VUCA es el acrónimo en inglés de Volatility, Uncertainty, Complexity y Ambiguity."
            },
            {
              "enunciado": "¿A qué dimensión del VUCA corresponde la velocidad y magnitud de los cambios en el mercado?",
              "opciones": [
                "Ambigüedad.",
                "Incertidumbre.",
                "Volatilidad.",
                "Complejidad."
              ],
              "respuesta": "Volatilidad.",
              "explicacion": "La volatilidad mide la velocidad y magnitud de los cambios; la incertidumbre es la imposibilidad de predecir y la ambigüedad la falta de claridad para interpretar."
            },
            {
              "enunciado": "¿Cuál de los cinco pilares ágiles consiste en una visión y propósito estratégicos compartidos que integran el esfuerzo de toda la organización?",
              "opciones": [
                "La red de equipos empoderados.",
                "La Estrella Polar (North Star).",
                "Los ciclos de decisión e iteración rápida.",
                "La tecnología de última generación."
              ],
              "respuesta": "La Estrella Polar (North Star).",
              "explicacion": "La Estrella Polar guía e integra el esfuerzo de todos hacia la creación de valor para los clientes."
            },
            {
              "enunciado": "¿En qué se basan los ciclos de decisión e iteración rápida?",
              "opciones": [
                "En planes anuales rígidos que no se modifican.",
                "En trabajar en períodos cortos, probando, evaluando y ajustando según la retroalimentación real del usuario.",
                "En decisiones exclusivas de la alta gerencia.",
                "En automatizar sin ninguna participación humana."
              ],
              "respuesta": "En trabajar en períodos cortos, probando, evaluando y ajustando según la retroalimentación real del usuario.",
              "explicacion": "La iteración corta con retroalimentación real permite corregir el rumbo rápido y reducir el riesgo."
            },
            {
              "enunciado": "¿Por qué suelen colapsar las organizaciones tradicionales ante un cisne negro?",
              "opciones": [
                "Por su rigidez estructural.",
                "Por su exceso de equipos autoorganizados.",
                "Por usar tecnología de última generación.",
                "Porque invierten demasiado en innovación."
              ],
              "respuesta": "Por su rigidez estructural.",
              "explicacion": "Las organizaciones mecanicistas no pueden reconfigurarse rápido; las ágiles en cambio reasignan recursos y adaptan su portafolio en tiempo real."
            },
            {
              "enunciado": "¿En qué se basa la resiliencia de una organización ágil frente a una disrupción externa?",
              "opciones": [
                "En mantener procesos y portafolio sin cambios.",
                "En reconfigurar procesos, reasignar recursos y adaptar el portafolio en tiempo real.",
                "En esperar a que la competencia marque el camino.",
                "En suspender la comunicación interna durante la crisis."
              ],
              "respuesta": "En reconfigurar procesos, reasignar recursos y adaptar el portafolio en tiempo real.",
              "explicacion": "La agilidad convierte la disrupción externa en una oportunidad de crecimiento gracias a su capacidad de reconfiguración."
            }
          ]
        },
        {
          "numero": 5,
          "titulo": "Teoría General de Sistemas (TGS) Aplicada a las Organizaciones",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Origen y enfoque de la Teoría General de Sistemas" },
            { "tipo": "parrafo", "texto": "La Teoría General de Sistemas, formulada por el biólogo Ludwig Von Bertalanffy, surgió como una respuesta crítica al enfoque reduccionista y mecanicista tradicional de la ciencia. Mientras que el modelo clásico intentaba comprender los fenómenos dividiéndolos en partes aisladas, la perspectiva sistémica propone un enfoque holístico e integrador, sosteniendo que las propiedades de un conjunto no pueden explicarse únicamente mediante el análisis individual de sus componentes." },
            { "tipo": "parrafo", "texto": "Aplicada al ámbito empresarial, la organización se concibe como un sistema social abierto y complejo. Esto implica que la empresa mantiene una interacción constante y bidireccional con el medio ambiente que la rodea, importando recursos para transformarlos y exportando resultados, a la vez que ajusta su comportamiento interno frente a los estímulos y restricciones del entorno." },
            { "tipo": "subtitulo", "texto": "Elementos fundamentales del sistema organizacional" },
            { "tipo": "lista", "items": [
              "Entradas o Insumos: todos los recursos físicos, financieros, informativos, tecnológicos y humanos que el sistema capta de su medio ambiente para iniciar sus actividades operativas.",
              "Proceso de Transformación: el conjunto de operaciones internas, tecnológicas y humanas que convierten las materias primas e información en bienes o servicios. También se lo denomina Caja Negra cuando se analizan solo los resultados.",
              "Salidas o Resultados: los productos finales, prestaciones de servicios, información procesada y desperdicios que el sistema devuelve al entorno externo.",
              "Retroalimentación o Feedback: el mecanismo mediante el cual parte de la salida regresa al sistema como información para evaluar el desempeño y corregir desviaciones en los procesos o en la selección de insumos.",
              "Entorno o Medio Ambiente: todos los factores externos que influyen en el sistema. Se divide en Microentorno (actores directos como clientes, proveedores y competidores) y Macroentorno (fuerzas socioeconómicas, legales, tecnológicas y políticas)."
            ] },
            { "tipo": "subtitulo", "texto": "Niveles de complejidad: suprasistema, sistema y subsistemas" },
            { "tipo": "parrafo", "texto": "La teoría establece que la realidad se organiza de manera jerárquica y modular en tres niveles de análisis interconectados: el Sistema es el objeto o unidad principal que se selecciona para ser estudiado en un momento determinado (por ejemplo, el área de producción de una planta industrial); el Suprasistema es el contexto o entorno de mayor escala que lo engloba, determinando sus límites e influencias superiores (la empresa en su totalidad o el sector industrial); y los Subsistemas son los componentes o departamentos menores que integran el sistema analizado, manteniendo relaciones de dependencia mutua entre sí (las áreas de marcado, corte y costura dentro de la fábrica)." },
            { "tipo": "subtitulo", "texto": "Propiedades sistémicas fundamentales" },
            { "tipo": "lista", "items": [
              "Sinergia: el resultado del sistema en su conjunto es cualitativamente superior a la suma aritmética de los resultados de sus partes individuales operando de forma aislada.",
              "Homeostasis: la capacidad de autorregulación del sistema para mantener un equilibrio dinámico y constante en sus variables internas frente a las perturbaciones del ambiente externo.",
              "Entropía: la tendencia natural de todo sistema hacia el desorden, la desorganización y la degradación de sus funciones con el paso del tiempo. Para combatirla, las organizaciones abiertas importan energía e información del entorno, generando Entropía Negativa o Neguentropía.",
              "Recursividad: todo sistema está compuesto por subsistemas que poseen sus propias características sistémicas y, a su vez, forma parte de un suprasistema más amplio en una cadena jerárquica continua."
            ] }
          ],
          "verdadero_falso": [
            {
              "enunciado": "La Teoría General de Sistemas fue formulada por Ludwig Von Bertalanffy y propone un enfoque holístico e integrador.",
              "respuesta": true,
              "explicacion": "Correcto: surgió como crítica al reduccionismo y al mecanicismo de la ciencia clásica."
            },
            {
              "enunciado": "Según el enfoque sistémico, las propiedades de un conjunto pueden explicarse analizando sus componentes por separado.",
              "respuesta": false,
              "explicacion": "La perspectiva sistémica sostiene lo contrario: las propiedades del conjunto no se explican únicamente por el análisis individual de sus partes."
            },
            {
              "enunciado": "La retroalimentación es el mecanismo por el cual parte de la salida regresa al sistema como información para evaluar el desempeño y corregir desviaciones.",
              "respuesta": true,
              "explicacion": "Correcto: el feedback permite corregir tanto los procesos como la selección de insumos."
            },
            {
              "enunciado": "El microentorno está integrado por fuerzas socioeconómicas, legales, tecnológicas y políticas.",
              "respuesta": false,
              "explicacion": "Esas fuerzas corresponden al macroentorno. El microentorno está formado por los actores directos: clientes, proveedores y competidores."
            },
            {
              "enunciado": "La homeostasis es la tendencia natural de todo sistema hacia el desorden y la desorganización con el paso del tiempo.",
              "respuesta": false,
              "explicacion": "Esa tendencia es la entropía. La homeostasis es la capacidad de autorregulación para mantener un equilibrio dinámico frente a las perturbaciones del ambiente."
            },
            {
              "enunciado": "La recursividad indica que todo sistema está compuesto por subsistemas y, a la vez, forma parte de un suprasistema más amplio.",
              "respuesta": true,
              "explicacion": "Correcto: la realidad se organiza en una cadena jerárquica continua de sistemas, subsistemas y suprasistemas."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "Para la Teoría General de Sistemas, la organización se concibe como:",
              "opciones": [
                "Una máquina cerrada y predecible.",
                "Un sistema social abierto y complejo, con interacción constante y bidireccional con su ambiente.",
                "Un conjunto de partes aisladas sin relación entre sí.",
                "Un subsistema exclusivo del núcleo operativo."
              ],
              "respuesta": "Un sistema social abierto y complejo, con interacción constante y bidireccional con su ambiente.",
              "explicacion": "La empresa importa recursos, los transforma, exporta resultados y ajusta su comportamiento interno según el entorno."
            },
            {
              "enunciado": "¿Cuándo se denomina Caja Negra al proceso de transformación?",
              "opciones": [
                "Cuando el sistema no recibe entradas.",
                "Cuando se analizan solo los resultados, sin observar las operaciones internas.",
                "Cuando el sistema está cerrado al entorno.",
                "Cuando no existe retroalimentación."
              ],
              "respuesta": "Cuando se analizan solo los resultados, sin observar las operaciones internas.",
              "explicacion": "La Caja Negra es el proceso de transformación visto solo por sus resultados: entradas y salidas, sin detalle de las operaciones internas."
            },
            {
              "enunciado": "Si se analiza el área de producción de una planta industrial como objeto de estudio, esa área representa:",
              "opciones": [
                "El suprasistema.",
                "El sistema.",
                "El macroentorno.",
                "La neguentropía."
              ],
              "respuesta": "El sistema.",
              "explicacion": "El sistema es la unidad principal seleccionada para el análisis; la empresa completa o el sector industrial serían su suprasistema."
            },
            {
              "enunciado": "Las áreas de marcado, corte y costura dentro de una fábrica de indumentaria son un ejemplo de:",
              "opciones": [
                "Suprasistemas.",
                "Subsistemas.",
                "Macroentorno.",
                "Salidas del sistema."
              ],
              "respuesta": "Subsistemas.",
              "explicacion": "Los subsistemas son los componentes o departamentos menores que integran el sistema, con relaciones de dependencia mutua."
            },
            {
              "enunciado": "¿Qué propiedad sostiene que el resultado del sistema en su conjunto es cualitativamente superior a la suma de sus partes operando de forma aislada?",
              "opciones": [
                "La homeostasis.",
                "La entropía.",
                "La sinergia.",
                "La recursividad."
              ],
              "respuesta": "La sinergia.",
              "explicacion": "La sinergia explica por qué el todo rinde más que la suma aritmética de las partes aisladas."
            },
            {
              "enunciado": "Para combatir la entropía, las organizaciones abiertas:",
              "opciones": [
                "Cierran sus límites al entorno.",
                "Importan energía e información del entorno, generando neguentropía.",
                "Reducen sus salidas al mínimo.",
                "Eliminan la retroalimentación."
              ],
              "respuesta": "Importan energía e información del entorno, generando neguentropía.",
              "explicacion": "La entropía negativa o neguentropía contrarresta la tendencia natural al desorden importando recursos e información del ambiente."
            }
          ]
        },
        {
          "numero": 6,
          "titulo": "Conceptos Fundamentales de Economía y Estructuras de Mercado",
          "contenido": [
            { "tipo": "subtitulo", "texto": "El problema de la escasez y las ramas de la economía" },
            { "tipo": "parrafo", "texto": "La economía es la ciencia social que estudia cómo administrar los recursos escasos de una sociedad para producir bienes y servicios destinados a satisfacer necesidades humanas que son ilimitadas. Esta brecha entre recursos finitos y necesidades infinitas configura el problema económico fundamental de la escasez, que obliga a los agentes a tomar decisiones de elección." },
            { "tipo": "parrafo", "texto": "La disciplina se divide en dos grandes ramas complementarias. La Microeconomía analiza el comportamiento individual de los agentes económicos: cómo las familias y las empresas toman decisiones en el mercado y cómo se determinan los precios relativos. La Macroeconomía estudia la economía en su conjunto a través de agregados globales como el Producto Bruto Interno, la tasa de inflación, el desempleo y las políticas fiscales o monetarias del Estado." },
            { "tipo": "subtitulo", "texto": "La frontera de posibilidades de producción y el flujo circular" },
            { "tipo": "parrafo", "texto": "La Frontera de Posibilidades de Producción (FPP) es un modelo gráfico que delimita las combinaciones máximas de bienes que una economía puede producir en un período determinado, dada una cantidad fija de recursos y un nivel tecnológico disponible. El gráfico divide el espacio de producción en tres zonas: un punto sobre la curva representa una producción eficiente, donde se explotan al máximo todos los recursos disponibles; un punto por debajo de la curva refleja ineficiencia, con recursos ociosos, desempleo o subutilización de la capacidad instalada; y un punto por encima o por fuera de la curva constituye un nivel inalcanzable con la dotación actual de factores, que requiere crecimiento económico, mayor inversión o innovación tecnológica." },
            { "tipo": "parrafo", "texto": "En el Flujo Circular de la Economía, las familias y las empresas interactúan en dos mercados principales. En el Mercado de Bienes y Servicios, las empresas venden lo que producen y las familias gastan su ingreso. En el Mercado de Factores de Producción, las familias aportan tierra, trabajo y capital a cambio de salarios, rentas y beneficios otorgados por las empresas." },
            { "tipo": "subtitulo", "texto": "Clasificación de los bienes y elasticidad de la demanda" },
            { "tipo": "parrafo", "texto": "Los bienes se clasifican según su función económica y su comportamiento frente a las variaciones del ingreso y del precio. Los bienes de primera necesidad son indispensables para la subsistencia cotidiana, mientras que los bienes de lujo satisfacen necesidades secundarias o de estatus." },
            { "tipo": "parrafo", "texto": "La Elasticidad Precio de la Demanda mide el grado de sensibilidad o respuesta de la cantidad demandada de un bien ante una variación de su precio. Los bienes de lujo presentan una demanda elástica: un aumento de precio genera una reducción proporcionalmente mayor en la cantidad demandada, porque los consumidores pueden prescindir fácilmente de ellos. En cambio, los bienes de primera necesidad poseen una demanda inelástica y responden débilmente a las fluctuaciones de precio debido a su carácter indispensable." },
            { "tipo": "subtitulo", "texto": "Estructuras de mercado y tipos de competencia" },
            { "tipo": "lista", "items": [
              "Monopolio: opera un único vendedor que domina la oferta total sin competidores directos, lo que le otorga la potestad de fijar precios.",
              "Oligopolio: un número reducido de empresas dominantes frente a una gran masa de demandantes, con fuerte interdependencia estratégica en sus políticas comerciales.",
              "Competencia Monopolística: numerosos vendedores que ofrecen productos sustitutos pero diferenciados por marca, calidad o diseño, con cierto margen de control sobre el precio.",
              "Competencia Perfecta: gran cantidad de compradores y vendedores con bienes homogéneos e información transparente, donde ningún agente influye individualmente en el precio.",
              "Monopsonio: existe un único comprador frente a múltiples vendedores ofertantes.",
              "Monopolio Bilateral: interactúan de forma directa un solo vendedor y un solo comprador."
            ] }
          ],
          "verdadero_falso": [
            {
              "enunciado": "El problema económico fundamental es la escasez: recursos finitos frente a necesidades humanas ilimitadas.",
              "respuesta": true,
              "explicacion": "Correcto: esa brecha obliga a los agentes a tomar decisiones de elección sobre cómo administrar los recursos."
            },
            {
              "enunciado": "La macroeconomía analiza las decisiones individuales de las familias y las empresas.",
              "respuesta": false,
              "explicacion": "Eso es objeto de la microeconomía. La macroeconomía estudia agregados globales como el PBI, la inflación, el desempleo y las políticas fiscales o monetarias."
            },
            {
              "enunciado": "Un punto por debajo de la frontera de posibilidades de producción refleja ineficiencia, con recursos ociosos o capacidad instalada subutilizada.",
              "respuesta": true,
              "explicacion": "Correcto: por debajo de la curva no se aprovechan todos los recursos disponibles."
            },
            {
              "enunciado": "Un punto por fuera de la frontera de posibilidades de producción es alcanzable si la economía utiliza todos sus recursos.",
              "respuesta": false,
              "explicacion": "Un punto por fuera es inalcanzable con la dotación actual de factores: requiere crecimiento económico, mayor inversión o innovación tecnológica."
            },
            {
              "enunciado": "Los bienes de lujo presentan una demanda elástica: un aumento de precio reduce proporcionalmente más la cantidad demandada.",
              "respuesta": true,
              "explicacion": "Correcto: al poder prescindir de ellos, los consumidores reaccionan con fuerza a los cambios de precio."
            },
            {
              "enunciado": "En el monopsonio existe un único vendedor frente a múltiples compradores.",
              "respuesta": false,
              "explicacion": "El monopsonio es lo inverso: un único comprador frente a múltiples vendedores. El único vendedor caracteriza al monopolio."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "En el mercado de factores de producción, las familias:",
              "opciones": [
                "Compran los bienes y servicios que producen las empresas.",
                "Aportan tierra, trabajo y capital a cambio de salarios, rentas y beneficios.",
                "Fijan los precios de todos los bienes de la economía.",
                "Venden productos terminados a las empresas."
              ],
              "respuesta": "Aportan tierra, trabajo y capital a cambio de salarios, rentas y beneficios.",
              "explicacion": "En el mercado de factores las familias ofrecen tierra, trabajo y capital; las empresas retribuyen con salarios, rentas y beneficios. Comprar bienes ocurre en el mercado de bienes y servicios."
            },
            {
              "enunciado": "Un punto ubicado sobre la curva de la frontera de posibilidades de producción representa:",
              "opciones": [
                "Ineficiencia por recursos ociosos.",
                "Producción eficiente, con máximo aprovechamiento de los recursos.",
                "Un nivel inalcanzable de producción.",
                "Desempleo y subutilización de la capacidad instalada."
              ],
              "respuesta": "Producción eficiente, con máximo aprovechamiento de los recursos.",
              "explicacion": "Sobre la curva se explotan al máximo todos los recursos disponibles; por debajo hay ineficiencia y por fuera, niveles inalcanzables."
            },
            {
              "enunciado": "¿Qué estructura de mercado se caracteriza por un número reducido de empresas dominantes frente a una gran masa de demandantes, con fuerte interdependencia estratégica?",
              "opciones": [
                "La competencia perfecta.",
                "El monopolio.",
                "El oligopolio.",
                "La competencia monopolística."
              ],
              "respuesta": "El oligopolio.",
              "explicacion": "En el oligopolio pocas empresas dominan la oferta y sus decisiones comerciales se afectan mutuamente."
            },
            {
              "enunciado": "¿Qué caracteriza a la competencia perfecta?",
              "opciones": [
                "Un único vendedor que fija el precio.",
                "Muchos compradores y vendedores con bienes homogéneos e información transparente, donde ningún agente influye individualmente en el precio.",
                "Productos diferenciados por marca o diseño, con margen de control sobre el precio.",
                "Un único comprador frente a múltiples vendedores."
              ],
              "respuesta": "Muchos compradores y vendedores con bienes homogéneos e información transparente, donde ningún agente influye individualmente en el precio.",
              "explicacion": "La competencia perfecta es el mercado más atomizado: bienes homogéneos, información transparente y precio determinado por el mercado."
            },
            {
              "enunciado": "En la competencia monopolística, los productos ofrecidos son:",
              "opciones": [
                "Homogéneos e indistinguibles entre vendedores.",
                "Sustitutos pero diferenciados por marca, calidad o diseño, lo que da cierto margen de control sobre el precio.",
                "Únicos, sin sustitutos cercanos.",
                "Siempre bienes de primera necesidad."
              ],
              "respuesta": "Sustitutos pero diferenciados por marca, calidad o diseño, lo que da cierto margen de control sobre el precio.",
              "explicacion": "Muchos vendedores ofrecen sustitutos diferenciados: la diferenciación otorga un margen limitado sobre el precio, a diferencia de la competencia perfecta."
            },
            {
              "enunciado": "El monopolio bilateral se caracteriza porque en el mercado:",
              "opciones": [
                "Hay muchos vendedores y un solo comprador.",
                "Hay un solo vendedor y muchos compradores.",
                "Interactúan un solo vendedor y un solo comprador.",
                "Hay muchos vendedores y muchos compradores con bienes homogéneos."
              ],
              "respuesta": "Interactúan un solo vendedor y un solo comprador.",
              "explicacion": "El monopolio bilateral combina monopolio (un vendedor) y monopsonio (un comprador) en una negociación directa."
            }
          ]
        },
        {
          "numero": 7,
          "titulo": "Productos, Servicios, Service Blueprint e Innovación",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Productos frente a servicios y caracterización de prestaciones" },
            { "tipo": "parrafo", "texto": "En el análisis organizacional es fundamental diferenciar los productos tangibles de los servicios intangibles. Los productos son bienes físicos que pueden ser fabricados, almacenados en depósitos, transportados y evaluados previa compra por parte del consumidor. En contraste, los servicios representan prestaciones intangibles, heterogéneas y perecederas, donde la producción y el consumo ocurren de forma simultánea en el denominado momento de la verdad." },
            { "tipo": "parrafo", "texto": "Debido a su naturaleza intangible, resulta imposible almacenar un servicio en inventario para responder a picos futuros de demanda, lo que exige una cuidadosa gestión de la capacidad operativa y de la demanda del cliente." },
            { "tipo": "subtitulo", "texto": "Los cuatro riesgos de la descripción verbal de servicios" },
            { "tipo": "parrafo", "texto": "Cuando el diseño de un servicio se realiza utilizando únicamente descripciones habladas o escritas, la organización enfrenta cuatro riesgos operativos críticos que distorsionan la prestación:" },
            { "tipo": "lista", "items": [
              "Simplificación en Exceso: las palabras resultan insuficientes para detallar la complejidad técnica y operativa de una experiencia de servicio real.",
              "Incompletitud: se omiten pasos o detalles operativos fundamentales al darlos por implícitos en la conversación.",
              "Subjetividad: cada persona interpreta los términos descriptivos según sus propias vivencias y expectativas personales.",
              "Interpretación Sesgada: los empleados de diferentes sectores analizan la descripción del servicio desde la perspectiva exclusiva de sus propios departamentos funcionales."
            ] },
            { "tipo": "subtitulo", "texto": "El esquema del servicio o Service Blueprint" },
            { "tipo": "parrafo", "texto": "Para neutralizar la subjetividad verbal y diseñar servicios con precisión objetiva se utiliza el Service Blueprint o Esquema del Servicio: un diagrama visual que mapea cronológicamente todas las interacciones del servicio desde la perspectiva del cliente." },
            { "tipo": "parrafo", "texto": "El Service Blueprint estructura el proceso trazando la Línea de Visibilidad, que divide formalmente a la organización en dos zonas de operación. El Front Office comprende la zona visible para el usuario, abarcando las interacciones físicas, el personal de contacto directo y los soportes materiales con los que interactúa el cliente. El Back Office comprende la zona no visible, donde se ejecutan los procesos de soporte, la logística interna y los sistemas informáticos que sustentan la operación sin contacto directo con el usuario." },
            { "tipo": "subtitulo", "texto": "Categorías de innovación en servicios" },
            { "tipo": "lista", "items": [
              "Grandes Innovaciones: definen nuevos servicios para mercados totalmente nuevos o aún no delimitados.",
              "Negocios Nuevos: nuevos servicios destinados a mercados ya existentes y atendidos por competidores.",
              "Nuevos Servicios para Mercados Atendidos: prestaciones que la competencia ya comercializa y nuestra empresa decide incorporar a su portafolio.",
              "Extensiones de Líneas de Servicio: agregar nuevas opciones o trayectos dentro de una oferta existente, como una aerolínea sumando un nuevo destino.",
              "Mejoras en los Servicios: el tipo de innovación más frecuente; busca incrementar la velocidad, eficiencia o calidad de una prestación actual.",
              "Cambios de Estilo: modificaciones exclusivamente estéticas o visuales en la apariencia del servicio, sin alterar sus procesos operativos de fondo."
            ] }
          ],
          "verdadero_falso": [
            {
              "enunciado": "Los servicios pueden almacenarse en inventario para responder a picos futuros de demanda.",
              "respuesta": false,
              "explicacion": "Por su naturaleza intangible y perecedera, los servicios no se pueden inventariar: exigen gestionar cuidadosamente la capacidad operativa y la demanda."
            },
            {
              "enunciado": "En los servicios, la producción y el consumo ocurren de forma simultánea en el denominado momento de la verdad.",
              "respuesta": true,
              "explicacion": "Correcto: a diferencia de los productos, el servicio se produce y se consume al mismo tiempo."
            },
            {
              "enunciado": "La simplificación en exceso es uno de los riesgos de describir un servicio únicamente con palabras.",
              "respuesta": true,
              "explicacion": "Correcto: las palabras resultan insuficientes para detallar la complejidad técnica y operativa real de la prestación."
            },
            {
              "enunciado": "La interpretación sesgada ocurre cuando cada sector analiza la descripción del servicio desde la perspectiva exclusiva de su propio departamento.",
              "respuesta": true,
              "explicacion": "Correcto: cada área funcional mira el servicio desde su sesgo departamental, distorsionando el diseño."
            },
            {
              "enunciado": "La línea de visibilidad del service blueprint divide al proceso en front office y back office.",
              "respuesta": true,
              "explicacion": "Correcto: la línea de visibilidad separa la zona visible para el cliente (front office) de la no visible (back office)."
            },
            {
              "enunciado": "Los cambios de estilo alteran los procesos operativos de fondo del servicio.",
              "respuesta": false,
              "explicacion": "Los cambios de estilo son modificaciones exclusivamente estéticas o visuales: no tocan los procesos operativos de fondo."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Cuál de las siguientes es una característica de los servicios?",
              "opciones": [
                "Son tangibles y se almacenan en depósitos.",
                "Son intangibles y perecederos, con producción y consumo simultáneos.",
                "Se evalúan antes de la compra y se transportan.",
                "Son homogéneos y estandarizables sin variación alguna."
              ],
              "respuesta": "Son intangibles y perecederos, con producción y consumo simultáneos.",
              "explicacion": "Los servicios son prestaciones intangibles, heterogéneas y perecederas, donde producción y consumo ocurren en el momento de la verdad."
            },
            {
              "enunciado": "¿Qué es el Service Blueprint?",
              "opciones": [
                "Un manual escrito con la descripción verbal del servicio.",
                "Un diagrama visual que mapea cronológicamente todas las interacciones del servicio desde la perspectiva del cliente.",
                "Una encuesta de satisfacción para clientes.",
                "El organigrama de la empresa de servicios."
              ],
              "respuesta": "Un diagrama visual que mapea cronológicamente todas las interacciones del servicio desde la perspectiva del cliente.",
              "explicacion": "El blueprint neutraliza la subjetividad de la descripción verbal con una representación visual y objetiva del proceso."
            },
            {
              "enunciado": "El back office de un service blueprint comprende:",
              "opciones": [
                "Las interacciones visibles para el cliente.",
                "Los procesos de soporte, la logística interna y los sistemas informáticos que operan sin contacto directo con el usuario.",
                "El personal de contacto directo y los soportes materiales.",
                "La línea de visibilidad y el front office."
              ],
              "respuesta": "Los procesos de soporte, la logística interna y los sistemas informáticos que operan sin contacto directo con el usuario.",
              "explicacion": "El back office es la zona no visible: todo lo que sustenta la operación detrás de la línea de visibilidad."
            },
            {
              "enunciado": "¿Qué tipo de innovación en servicios busca incrementar la velocidad, la eficiencia o la calidad de una prestación actual, y es el más frecuente?",
              "opciones": [
                "Las grandes innovaciones.",
                "Los negocios nuevos.",
                "Las mejoras en los servicios.",
                "Los cambios de estilo."
              ],
              "respuesta": "Las mejoras en los servicios.",
              "explicacion": "Las mejoras representan el tipo de innovación más frecuente, sin crear un servicio nuevo ni cambiar su apariencia solamente."
            },
            {
              "enunciado": "Una aerolínea que suma un nuevo destino dentro de su oferta existente realiza una:",
              "opciones": [
                "Extensión de línea de servicio.",
                "Cambio de estilo.",
                "Gran innovación.",
                "Mejora en los servicios."
              ],
              "respuesta": "Extensión de línea de servicio.",
              "explicacion": "Las extensiones agregan nuevas opciones o trayectos dentro de una oferta existente, como un nuevo destino."
            },
            {
              "enunciado": "¿Qué riesgo de la descripción verbal se produce porque las palabras resultan insuficientes para detallar la complejidad técnica y operativa real del servicio?",
              "opciones": [
                "La incompletitud.",
                "La subjetividad.",
                "La simplificación en exceso.",
                "La interpretación sesgada."
              ],
              "respuesta": "La simplificación en exceso.",
              "explicacion": "La simplificación en exceso es la limitación del lenguaje para capturar toda la complejidad del servicio; la incompletitud es omitir pasos y la subjetividad, interpretar según vivencias propias."
            }
          ]
        },
        {
          "numero": 8,
          "titulo": "Matriz BCG, Desplazamiento de la FPP, Tipos de Bienes, Matriz Ansoff y Pruebas de Mercado",
          "contenido": [
            { "tipo": "subtitulo", "texto": "Matriz BCG de portafolio de productos" },
            { "tipo": "parrafo", "texto": "La Matriz del Boston Consulting Group es una herramienta de análisis estratégico que evalúa la cartera de productos o servicios de una empresa en función de dos variables: la tasa de crecimiento del mercado y la participación relativa de la empresa en dicho mercado. A partir de esta combinación, los productos se clasifican en cuatro cuadrantes:" },
            { "tipo": "lista", "items": [
              "Vaca Lechera: opera en mercados maduros de bajo crecimiento con alta participación relativa. Genera flujos de fondos constantes y elevados con requerimientos mínimos de inversión, y es la fuente principal de financiamiento del resto de la empresa.",
              "Incógnita o Signo de Interrogación: participa en mercados de alto crecimiento con baja participación. Requiere elevadas inversiones para desarrollar su tecnología y captar clientes, con incertidumbre sobre si logrará consolidarse o desaparecerá.",
              "Estrella: alta participación en mercados de rápido crecimiento. Genera importantes ingresos pero exige inversiones continuas para sostener su liderazgo frente a los competidores.",
              "Perro: baja participación en mercados de bajo crecimiento o estancados. Genera escasa liquidez y suele requerir reestructuraciones o su eventual eliminación."
            ] },
            { "tipo": "parrafo", "texto": "Un riesgo estratégico habitual ocurre cuando una empresa concentra su oferta solo en productos Incógnita y Estrella: aunque representan el futuro, exigen un flujo de caja permanente que, al no contar con un producto Vaca Lechera maduro que aporte liquidez estable, puede comprometer la solvencia financiera de la organización." },
            { "tipo": "subtitulo", "texto": "Desplazamiento de la frontera de posibilidades de producción" },
            { "tipo": "parrafo", "texto": "La Frontera de Posibilidades de Producción delimita la capacidad máxima de generación de bienes de una economía con los factores productivos existentes. Mientras que ubicarse sobre la curva refleja eficiencia y situarse por debajo representa ineficiencia, un cambio estructural en las condiciones del sistema desplaza la posición de la frontera misma. Un avance tecnológico generalizado, la automatización de procesos o un incremento real en la dotación de capital y mano de obra desplazan la curva entera de la FPP hacia afuera y hacia arriba. Este movimiento representa un crecimiento económico genuino, que habilita a la sociedad a alcanzar niveles de producción que antes resultaban inalcanzables." },
            { "tipo": "subtitulo", "texto": "Clasificación económica de bienes: bienes de capital frente a bienes de consumo" },
            { "tipo": "parrafo", "texto": "Los bienes económicos se categorizan según su destino y función dentro del proceso productivo. Los Bienes de Consumo están destinados a la satisfacción directa de las necesidades humanas finales de los individuos o familias; se dividen en durables, como un automóvil o un electrodoméstico, y no durables, como los alimentos o medicamentos que se agotan con su primer uso. Los Bienes de Capital, también denominados bienes de inversión, son bienes durables utilizados por las empresas no para el consumo directo sino para producir otros bienes o servicios: la adquisición de servidores informáticos, maquinaria industrial o infraestructura edilicia constituye una inversión en bienes de capital, ya que incrementa la capacidad productiva y operativa de la firma a largo plazo." },
            { "tipo": "subtitulo", "texto": "Matriz de Ansoff de estrategias de crecimiento" },
            { "tipo": "parrafo", "texto": "La Matriz de Ansoff o Matriz de Producto/Mercado clasifica las alternativas de crecimiento estratégico cruzando dos ejes: productos o servicios (actuales o nuevos) y mercados (actuales o nuevos). Se definen cuatro estrategias principales:" },
            { "tipo": "lista", "items": [
              "Penetración de Mercado: incrementar las ventas de los servicios actuales en los mercados actuales mediante campañas comerciales más agresivas o fidelización de clientes.",
              "Desarrollo de Mercado: introducir los servicios actuales en nuevos mercados o segmentos, expandiéndose a nuevas zonas geográficas o dirigiéndose a un perfil demográfico diferente.",
              "Desarrollo de Producto o Servicio: crear y lanzar nuevos servicios orientados a los mercados actuales que la empresa ya atiende y conoce.",
              "Diversificación: lanzar nuevos servicios en mercados totalmente nuevos, la estrategia de mayor riesgo al operar fuera de la zona de experiencia de la firma."
            ] },
            { "tipo": "subtitulo", "texto": "Pruebas de mercado y evaluación técnica de la eficiencia" },
            { "tipo": "parrafo", "texto": "Para mitigar el riesgo financiero antes de lanzar masivamente un nuevo producto o servicio, las empresas recurren a pruebas de mercado. El Mercado de Prueba Controlado consiste en comercializar el nuevo servicio en canales o establecimientos seleccionados bajo condiciones de prueba, regulando variables como precio, publicidad y exhibición. Esta técnica permite medir la aceptación real del consumidor y corregir fallas operativas a un costo reducido, aunque presenta la desventaja de alertar a los competidores sobre la innovación." },
            { "tipo": "parrafo", "texto": "En el análisis de las operaciones internas, la Eficiencia evalúa la relación matemática entre los insumos utilizados y los productos o resultados obtenidos. Si un departamento logra reducir los tiempos de procesamiento de un servicio a la mitad utilizando exactamente la misma estructura de costos y personal, el proceso se clasifica como eficiente, porque logró maximizar el rendimiento de los recursos productivos disponibles." }
          ],
          "verdadero_falso": [
            {
              "enunciado": "Los productos Vaca Lechera operan en mercados de bajo crecimiento con alta participación relativa y generan flujos de fondos constantes con requerimientos mínimos de inversión.",
              "respuesta": true,
              "explicacion": "Correcto: la Vaca Lechera es la fuente principal de financiamiento del resto de la cartera."
            },
            {
              "enunciado": "Los productos Incógnita requieren elevadas inversiones para desarrollarse y existe incertidumbre sobre si lograrán consolidarse.",
              "respuesta": true,
              "explicacion": "Correcto: participan en mercados de alto crecimiento con baja participación, y su futuro es incierto."
            },
            {
              "enunciado": "Los productos Estrella generan altos ingresos y no necesitan inversiones continuas.",
              "respuesta": false,
              "explicacion": "Los Estrella sí generan importantes ingresos, pero exigen inversiones continuas para sostener el liderazgo frente a los competidores."
            },
            {
              "enunciado": "Un avance tecnológico generalizado que desplaza la FPP hacia afuera y hacia arriba representa un crecimiento económico genuino.",
              "respuesta": true,
              "explicacion": "Correcto: el desplazamiento habilita niveles de producción antes inalcanzables con la dotación previa de factores."
            },
            {
              "enunciado": "Los bienes de capital son bienes durables que las empresas usan para producir otros bienes, como maquinaria o servidores informáticos.",
              "respuesta": true,
              "explicacion": "Correcto: son bienes de inversión que incrementan la capacidad productiva de la firma a largo plazo."
            },
            {
              "enunciado": "El mercado de prueba controlado tiene como desventaja alertar a los competidores sobre la innovación.",
              "respuesta": true,
              "explicacion": "Correcto: a cambio de medir la aceptación real a costo reducido, la prueba expone la innovación ante la competencia."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "Un producto con baja participación en un mercado de bajo crecimiento o estancado, que genera escasa liquidez y suele requerir reestructuración o eliminación, se clasifica como:",
              "opciones": [
                "Estrella.",
                "Vaca Lechera.",
                "Perro.",
                "Incógnita."
              ],
              "respuesta": "Perro.",
              "explicacion": "El cuadrante Perro combina baja participación con mercados estancados: escasa liquidez y candidato a reestructuración o salida."
            },
            {
              "enunciado": "¿Cuál es el riesgo de concentrar la oferta solo en productos Incógnita y Estrella?",
              "opciones": [
                "No innovar lo suficiente.",
                "Comprometer la solvencia financiera al no contar con una Vaca Lechera madura que aporte liquidez estable.",
                "Acumular demasiada liquidez sin invertir.",
                "Dejar de crecer en el mercado."
              ],
              "respuesta": "Comprometer la solvencia financiera al no contar con una Vaca Lechera madura que aporte liquidez estable.",
              "explicacion": "Incógnita y Estrella demandan flujo de caja permanente; sin una Vaca Lechera que financie, la solvencia queda comprometida."
            },
            {
              "enunciado": "¿Qué provoca que la frontera de posibilidades de producción se desplace hacia afuera y hacia arriba?",
              "opciones": [
                "El desempleo y los recursos ociosos.",
                "Un avance tecnológico generalizado, la automatización o un incremento real en la dotación de capital y mano de obra.",
                "Producir por debajo de la curva.",
                "Reducir la inversión en innovación."
              ],
              "respuesta": "Un avance tecnológico generalizado, la automatización o un incremento real en la dotación de capital y mano de obra.",
              "explicacion": "El desplazamiento de la curva refleja un crecimiento económico genuino, distinto de moverse hacia la curva o quedarse por debajo."
            },
            {
              "enunciado": "Un automóvil y un electrodoméstico son ejemplos de:",
              "opciones": [
                "Bienes de capital.",
                "Bienes de consumo durables.",
                "Bienes de consumo no durables.",
                "Servicios intangibles."
              ],
              "respuesta": "Bienes de consumo durables.",
              "explicacion": "Los bienes de consumo satisfacen necesidades finales de las familias; los durables, como el auto o el electrodoméstico, no se agotan con el primer uso."
            },
            {
              "enunciado": "La estrategia de introducir los servicios actuales en nuevos mercados o segmentos de clientes se denomina:",
              "opciones": [
                "Penetración de mercado.",
                "Desarrollo de mercado.",
                "Desarrollo de producto.",
                "Diversificación."
              ],
              "respuesta": "Desarrollo de mercado.",
              "explicacion": "En la matriz de Ansoff, desarrollo de mercado combina servicios actuales con mercados nuevos; la penetración usa mercados actuales."
            },
            {
              "enunciado": "El mercado de prueba controlado permite:",
              "opciones": [
                "Medir la aceptación real del consumidor y corregir fallas operativas a un costo reducido.",
                "Lanzar el producto masivamente sin ningún riesgo.",
                "Evitar que los competidores se enteren de la innovación.",
                "Eliminar la necesidad de publicidad y exhibición."
              ],
              "respuesta": "Medir la aceptación real del consumidor y corregir fallas operativas a un costo reducido.",
              "explicacion": "La prueba se hace en canales seleccionados regulando precio, publicidad y exhibición; su desventaja es alertar a los competidores."
            },
            {
              "enunciado": "Un departamento reduce a la mitad los tiempos de procesamiento de un servicio usando exactamente la misma estructura de costos y personal. Según el análisis de eficiencia, el proceso es:",
              "opciones": [
                "Ineficiente, porque redujo los tiempos de procesamiento.",
                "Eficiente, porque maximizó el rendimiento de los recursos productivos disponibles.",
                "Inalcanzable, porque la eficiencia depende solo de la tecnología.",
                "Neutro, porque la eficiencia mide solo los costos."
              ],
              "respuesta": "Eficiente, porque maximizó el rendimiento de los recursos productivos disponibles.",
              "explicacion": "La eficiencia evalúa la relación entre insumos y resultados: con los mismos recursos se obtiene más resultado, por lo tanto es un proceso eficiente."
            }
          ]
        }
      ]
    }
    """;
}
