namespace UnlamStudy.Application.Seed;

/// <summary>
/// Guía de práctica con las preguntas del primer parcial tomado la semana pasada (temas 1 y 2).
/// Cada tema es una versión con su ronda de Verdadero/Falso y Multiple Choice,
/// respetando las respuestas correctas originales y con explicación en cada pregunta.
/// </summary>
public static class RecentMidtermsGuide
{
    /// <summary>Código de la materia de primer año.</summary>
    public const string SubjectCode = "03632";

    /// <summary>Título de la guía; se usa para no volver a importarla.</summary>
    public const string Title = "Primer parcial — Repaso de los 2 temas";

    public static string JsonDocument => Document;

    private const string Document = """
    {
      "titulo": "Primer parcial — Repaso de los 2 temas",
      "descripcion": "El primer parcial tomado la semana pasada (temas 1 y 2), convertido en rondas de práctica: Verdadero/Falso y Multiple Choice con su explicación.",
      "temas": [
        {
          "numero": 1,
          "titulo": "Tema 1 — Organizaciones, Mintzberg, producto y mercado",
          "contenido": [
            { "tipo": "parrafo", "texto": "Preguntas del tema 1 del primer parcial tomado la semana pasada, adaptadas a las rondas de práctica: primero Verdadero/Falso y después Multiple Choice. Las respuestas correctas son las del parcial original; al responder mal vas a ver la explicación." }
          ],
          "verdadero_falso": [
            {
              "enunciado": "Según Mintzberg, la tecnoestructura realiza el trabajo básico directamente relacionado con la producción de bienes y servicios.",
              "respuesta": false,
              "explicacion": "Ese trabajo lo realiza el núcleo de operaciones (o núcleo operativo). La tecnoestructura diseña y estandariza procesos."
            },
            {
              "enunciado": "Las organizaciones informales no afectan los procesos formales de una empresa y aparecen explícitamente en su organigrama.",
              "respuesta": false,
              "explicacion": "Las organizaciones informales pueden afectar los procesos formales; surgen de relaciones espontáneas y no aparecen explícitamente en el organigrama."
            },
            {
              "enunciado": "El desarrollo de productos es un proceso estrictamente lineal que comienza con el diseño detallado antes del análisis de viabilidad.",
              "respuesta": false,
              "explicacion": "El desarrollo de nuevos productos avanza por etapas iterativas: primero se analiza la viabilidad del concepto y del negocio, y recién después se diseña y desarrolla el producto."
            },
            {
              "enunciado": "Las pruebas de mercado simuladas son muy costosas, duran varios meses y exponen el producto a los competidores desde el principio.",
              "respuesta": false,
              "explicacion": "Son menos costosas y no exponen el producto abiertamente a la competencia; las que duran meses y lo muestran al mercado son las pruebas comerciales."
            },
            {
              "enunciado": "La gestión funcional tradicional es especialmente adecuada para entornos dinámicos e inciertos porque sus procesos están fragmentados.",
              "respuesta": false,
              "explicacion": "La fragmentación en silos hace que la gestión funcional tradicional funcione mal en entornos dinámicos e inciertos; para eso se necesitan equipos integrados y enfoques ágiles."
            },
            {
              "enunciado": "Si un emprendedor vende un producto con demanda muy elástica y aumenta su precio, manteniendo constantes las demás variables y sin inflación, sus beneficios aumentan.",
              "respuesta": false,
              "explicacion": "Al ser elástica, un aumento de precio provoca una caída más que proporcional en la cantidad demandada y el ingreso total se reduce."
            },
            {
              "enunciado": "Un punto situado por fuera de la frontera de posibilidades de producción (FPP) representa pleno empleo y uso eficiente de los recursos.",
              "respuesta": false,
              "explicacion": "Los puntos por fuera o por encima de la FPP son inalcanzables con los recursos actuales; los puntos eficientes con pleno empleo se ubican sobre la curva."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Por qué es más apropiado definir una organización virtual como no convencional?",
              "opciones": [
                "Porque mantiene intacta la infraestructura física y solo delega tareas administrativas.",
                "Porque minimiza la infraestructura física —como oficinas y contacto presencial— y depende de las tecnologías de la información.",
                "Porque funciona exclusivamente mediante la estandarización estricta de sus procesos internos.",
                "Porque su organigrama reproduce exactamente el modelo funcional tradicional."
              ],
              "respuesta": "Porque minimiza la infraestructura física —como oficinas y contacto presencial— y depende de las tecnologías de la información.",
              "explicacion": "La organización virtual se apoya en las tecnologías de la información y reduce al mínimo la infraestructura física (oficinas, presencia), por eso es no convencional."
            },
            {
              "enunciado": "En las pruebas de mercado comerciales, ¿qué tipo de prueba sigue el comportamiento de los consumidores en tiendas específicas mediante datos de las cajas registradoras?",
              "opciones": [
                "Prueba de mercado simulada",
                "Prueba en el hogar (panel de consumidores)",
                "Prueba de mercado controlada",
                "Prueba de laboratorio de mercado"
              ],
              "respuesta": "Prueba de mercado controlada",
              "explicacion": "La prueba de mercado controlada sigue el comportamiento de compra en tiendas específicas a través de los datos de las cajas registradoras."
            },
            {
              "enunciado": "¿Cuál de las cinco partes de una organización de Mintzberg adopta la perspectiva más amplia y abstracta, toma decisiones a largo plazo y realiza menos trabajo repetitivo?",
              "opciones": [
                "La cumbre estratégica",
                "La tecnoestructura",
                "El núcleo de operaciones",
                "El staff de apoyo"
              ],
              "respuesta": "La cumbre estratégica",
              "explicacion": "La cumbre estratégica tiene la perspectiva más amplia y abstracta de la organización, decide a largo plazo y hace menos trabajo repetitivo."
            },
            {
              "enunciado": "¿En qué etapa del ciclo de vida del producto las ventas son bajas, los costos altos, las ganancias negativas o nulas, y el marketing busca crear conciencia y fomentar la prueba?",
              "opciones": [
                "En la etapa de crecimiento",
                "En la etapa de introducción",
                "En la etapa de madurez",
                "En la etapa de declive"
              ],
              "respuesta": "En la etapa de introducción",
              "explicacion": "En la introducción las ventas son bajas y los costos altos (ganancias nulas o negativas); el marketing busca crear conciencia y fomentar la prueba."
            },
            {
              "enunciado": "¿En qué etapa del desarrollo de nuevos productos se requiere por primera vez una inversión considerable para convertir el concepto en un producto físico?",
              "opciones": [
                "En la generación y tamizado de ideas",
                "En el desarrollo y prueba del concepto",
                "En el desarrollo del producto (incluida la creación de un prototipo)",
                "En la prueba de mercado"
              ],
              "respuesta": "En el desarrollo del producto (incluida la creación de un prototipo)",
              "explicacion": "El desarrollo del producto es la etapa donde el concepto se convierte en un producto físico (prototipo) y aparece la primera inversión considerable."
            },
            {
              "enunciado": "En el análisis BCG, una empresa que solo tiene productos en los cuadrantes de interrogante y estrella tiene una matriz ______.",
              "opciones": [
                "Una matriz desnutrida",
                "Una matriz equilibrada",
                "Una matriz saludable",
                "Una matriz ideal"
              ],
              "respuesta": "Una matriz desnutrida",
              "explicacion": "Si la cartera solo tiene interrogantes y estrellas (sin vacas lecheras que generen liquidez), la matriz es desnutrida."
            },
            {
              "enunciado": "En la matriz BCG, ¿qué caracteriza a los productos “MACA” (Vaca lechera)?",
              "opciones": [
                "Alto crecimiento del mercado y alta participación; requieren inversión constante para sostener el crecimiento.",
                "Bajo crecimiento del mercado y alta participación de mercado; generan liquidez para financiar la innovación.",
                "Bajo crecimiento del mercado y baja participación de mercado; son candidatos a desinvertir.",
                "Alto crecimiento del mercado y baja participación de mercado; exigen decidir si se invierte o se abandona."
              ],
              "respuesta": "Bajo crecimiento del mercado y alta participación de mercado; generan liquidez para financiar la innovación.",
              "explicacion": "La vaca lechera tiene alta participación en un mercado de bajo crecimiento: genera liquidez que financia la innovación y a las estrellas."
            },
            {
              "enunciado": "En una organización ágil, ¿cómo se llama la visión y el propósito compartidos que guían a los equipos y ayudan a que las partes interesadas se sientan involucradas?",
              "opciones": [
                "La Brújula Estratégica",
                "El Manifiesto Ágil",
                "La Estrella Polar",
                "La Misión Departamental"
              ],
              "respuesta": "La Estrella Polar",
              "explicacion": "En las organizaciones ágiles, la Estrella Polar es la visión y el propósito compartidos que alinean a los equipos e involucran a las partes interesadas."
            },
            {
              "enunciado": "¿Qué estructura organizativa rompe el principio clásico de unidad de mando al otorgarle autoridad al empleado tanto un gerente funcional como un gerente de proyecto?",
              "opciones": [
                "Estructura funcional",
                "Estructura divisional",
                "Estructura híbrida",
                "Estructura matricial"
              ],
              "respuesta": "Estructura matricial",
              "explicacion": "La estructura matricial otorga doble autoridad (funcional y de proyecto) y por eso rompe la unidad de mando. (La grabación de la clase decía “divisional”, pero conceptualmente la que rompe la unidad de mando es la matricial)."
            },
            {
              "enunciado": "En las etapas del desarrollo de nuevos servicios, ¿qué incluye la fase de planificación?",
              "opciones": [
                "Incluye únicamente la construcción del prototipo y las pruebas piloto con clientes reales.",
                "Incluye la estrategia de negocios y del nuevo servicio, la generación y tamizado/filtrado de ideas, el desarrollo y prueba del concepto, y el análisis de negocio/viabilidad financiera.",
                "Incluye solo la entrega del servicio, la postventa y la evaluación de la satisfacción.",
                "Incluye exclusivamente la fijación de precios, la publicidad y la selección de canales."
              ],
              "respuesta": "Incluye la estrategia de negocios y del nuevo servicio, la generación y tamizado/filtrado de ideas, el desarrollo y prueba del concepto, y el análisis de negocio/viabilidad financiera.",
              "explicacion": "La fase de planificación del desarrollo de nuevos servicios abarca la estrategia, la generación y filtrado de ideas, el desarrollo y prueba del concepto y el análisis de negocio."
            },
            {
              "enunciado": "Al describir un nuevo servicio únicamente con palabras, ¿cuál de las siguientes opciones no corresponde a uno de los cuatro riesgos principales?",
              "opciones": [
                "Simplificación excesiva",
                "Incompletitud (falta de información)",
                "Variabilidad operativa",
                "Distorsión"
              ],
              "respuesta": "Variabilidad operativa",
              "explicacion": "Los cuatro riesgos principales son simplificación excesiva, incompletitud, subjetividad/interpretación sesgada y distorsión; “variabilidad operativa” no es uno de ellos."
            },
            {
              "enunciado": "Clasificá cada costo de una empresa de autobuses: combustible utilizado por los autobuses; salarios de los conductores; mantenimiento mensual programado de cada vehículo; peajes pagados por viaje.",
              "opciones": [
                "Variable; Fijo; Fijo; Variable",
                "Fijo; Fijo; Variable; Variable",
                "Variable; Variable; Fijo; Fijo",
                "Fijo; Variable; Variable; Fijo"
              ],
              "respuesta": "Variable; Fijo; Fijo; Variable",
              "explicacion": "El combustible y los peajes dependen de los viajes (variables); los salarios de los conductores y el mantenimiento mensual programado no dependen del volumen (fijos)."
            },
            {
              "enunciado": "Un mercado con un solo vendedor y un solo comprador se llama ______.",
              "opciones": [
                "Monopolio",
                "Monopolio bilateral",
                "Monopsonio",
                "Oligopolio"
              ],
              "respuesta": "Monopolio bilateral",
              "explicacion": "El monopolio bilateral combina un único vendedor (monopolio) con un único comprador (monopsonio)."
            }
          ]
        },
        {
          "numero": 2,
          "titulo": "Tema 2 — Estructuras, BCG, nuevos servicios y economía",
          "contenido": [
            { "tipo": "parrafo", "texto": "Preguntas del tema 2 del primer parcial tomado la semana pasada, adaptadas a las rondas de práctica: primero Verdadero/Falso y después Multiple Choice. Las respuestas correctas son las del parcial original; al responder mal vas a ver la explicación." }
          ],
          "verdadero_falso": [
            {
              "enunciado": "La organización formal surge espontáneamente por las relaciones de amistad y afinidad entre los empleados.",
              "respuesta": false,
              "explicacion": "La organización formal se diseña de manera implícita u oficial y se plasma en el organigrama; la informal es la que surge espontáneamente."
            },
            {
              "enunciado": "En una empresa de economía mixta donde el Estado posee más del 51 % del capital, la administración y la supervisión se comparten por igual entre el Estado y los propietarios privados.",
              "respuesta": false,
              "explicacion": "El control decisorio y la mayoría accionaria le corresponden al Estado al poseer la mayoría absoluta del capital."
            },
            {
              "enunciado": "La capacitación enseña conocimientos y habilidades relacionados con un puesto; la indoctrinación socializa formalmente a los miembros para que interioricen las normas de la organización.",
              "respuesta": true,
              "explicacion": "Correcto: son los dos mecanismos de socialización del diseño organizacional; la capacitación se orienta al puesto y la indoctrinación a las normas y valores de la organización."
            },
            {
              "enunciado": "El análisis del valor se utiliza únicamente antes de producir bienes y no requiere cambios importantes en el proceso de producción.",
              "respuesta": false,
              "explicacion": "El análisis del valor busca reducir costos manteniendo el valor y se aplica también sobre productos ya existentes; sus conclusiones suelen derivar en rediseños del producto y del proceso."
            },
            {
              "enunciado": "Los cambios de estilo son el tipo de innovación más común en el desarrollo de nuevos servicios.",
              "respuesta": false,
              "explicacion": "Los cambios de estilo son solo variaciones superficiales de apariencia del servicio y no representan el tipo de innovación más común en el desarrollo de nuevos servicios."
            },
            {
              "enunciado": "Ofrecer nuevos servicios a mercados que una empresa ya atiende significa ofrecer un servicio que no existe en el mercado y que sus competidores no tienen.",
              "respuesta": false,
              "explicacion": "Un servicio nuevo para mercados ya atendidos es una extensión o desarrollo para el mercado actual. Un servicio que no existe en el mercado correspondería a una innovación radical o un nuevo servicio para el mundo."
            },
            {
              "enunciado": "En un mercado oligopólico hay pocos vendedores y muchos compradores, y los vendedores fijan el precio del mercado.",
              "respuesta": false,
              "explicacion": "En el oligopolio hay pocos vendedores, pero existe interdependencia estratégica: no fijan el precio de forma totalmente arbitraria, sino considerando las acciones de sus competidores."
            },
            {
              "enunciado": "En muchos países, el Estado regula el precio de venta de los medicamentos porque su demanda es perfectamente inelástica.",
              "respuesta": true,
              "explicacion": "Correcto: al ser un bien de primera necesidad con demanda muy inelástica (prácticamente fija), muchos Estados regulan su precio de venta."
            }
          ],
          "multiple_choice": [
            {
              "enunciado": "¿Qué establece el principio de unidad de mando?",
              "opciones": [
                "Cada integrante de la organización debe recibir órdenes de un solo superior.",
                "Cada gerente funcional puede dar órdenes directas a cualquier empleado de cualquier área.",
                "Las decisiones de todas las áreas deben tomarse de forma colegiada entre los supervisores.",
                "Cada unidad debe reportar a dos jefaturas para reforzar el control."
              ],
              "respuesta": "Cada integrante de la organización debe recibir órdenes de un solo superior.",
              "explicacion": "La unidad de mando establece que cada integrante recibe órdenes de un solo superior; la estructura matricial es la que rompe este principio."
            },
            {
              "enunciado": "¿Qué estructura combina departamentos funcionales centralizados con divisiones descentralizadas por producto o mercado?",
              "opciones": [
                "Estructura matricial",
                "Estructura híbrida",
                "Estructura funcional pura",
                "Estructura en red"
              ],
              "respuesta": "Estructura híbrida",
              "explicacion": "La estructura híbrida combina departamentos funcionales centralizados con divisiones descentralizadas por producto o mercado."
            },
            {
              "enunciado": "¿Qué tipo de organizaciones coordinan sus actividades principalmente mediante la formalización y la estandarización de procesos?",
              "opciones": [
                "Las adhocracias, que ajustan sus procesos de forma flexible.",
                "Las burocracias (Burocracia Mecánica).",
                "Las organizaciones misioneras, guiadas por una ideología compartida.",
                "Las organizaciones políticas, guiadas por negociaciones de poder."
              ],
              "respuesta": "Las burocracias (Burocracia Mecánica).",
              "explicacion": "Las burocracias coordinan principalmente mediante la formalización del comportamiento y la estandarización de los procesos de trabajo."
            },
            {
              "enunciado": "¿Cuál es la secuencia correcta entre la matriz BCG y el ciclo de vida del producto?",
              "opciones": [
                "Interrogante: Introducción; Estrella: Crecimiento; Vaca lechera: Madurez; Perro: Declive.",
                "Interrogante: Crecimiento; Estrella: Introducción; Vaca lechera: Declive; Perro: Madurez.",
                "Interrogante: Declive; Estrella: Madurez; Vaca lechera: Crecimiento; Perro: Introducción.",
                "Interrogante: Madurez; Estrella: Declive; Vaca lechera: Introducción; Perro: Crecimiento."
              ],
              "respuesta": "Interrogante: Introducción; Estrella: Crecimiento; Vaca lechera: Madurez; Perro: Declive.",
              "explicacion": "El interrogante se asocia a la introducción, la estrella al crecimiento, la vaca lechera a la madurez y el perro al declive."
            },
            {
              "enunciado": "En la clasificación jurídica, las sociedades anónimas son empresas de ______.",
              "opciones": [
                "Personas",
                "Capital",
                "Economía mixta"
              ],
              "respuesta": "Capital",
              "explicacion": "La S.A. es una sociedad de capital: su capital se divide en acciones y la responsabilidad de los socios se limita al capital aportado."
            },
            {
              "enunciado": "Durante la fase de crecimiento del producto, ¿qué estrategia comercial se recomienda?",
              "opciones": [
                "Reducir la promoción al mínimo y desinvertir en los canales de distribución.",
                "Ofrecer extensiones del producto, usar precios de penetración y adoptar una distribución intensiva.",
                "Segmentar el mercado y maximizar la rentabilidad con precios altos y poca promoción.",
                "Descontinuar las variedades y liquidar el inventario restante."
              ],
              "respuesta": "Ofrecer extensiones del producto, usar precios de penetración y adoptar una distribución intensiva.",
              "explicacion": "En el crecimiento se busca ganar participación de mercado: extensiones de producto, precios de penetración y distribución intensiva."
            },
            {
              "enunciado": "¿Qué tres factores de producción coordina una empresa mediante el uso de la tecnología?",
              "opciones": [
                "Insumos, productos y servicios.",
                "Tierra, capital y trabajo.",
                "Oferta, demanda y precio.",
                "Materias primas, energía y dinero."
              ],
              "respuesta": "Tierra, capital y trabajo.",
              "explicacion": "La empresa coordina los tres factores clásicos de producción —tierra, capital y trabajo— utilizando tecnología."
            },
            {
              "enunciado": "¿Qué término describe la probabilidad de que un producto o servicio funcione de acuerdo con sus especificaciones durante un período determinado?",
              "opciones": [
                "Conformidad",
                "Durabilidad",
                "Confiabilidad",
                "Estética"
              ],
              "respuesta": "Confiabilidad",
              "explicacion": "La confiabilidad es la probabilidad de que el producto o servicio funcione según sus especificaciones durante un período determinado."
            },
            {
              "enunciado": "Según el texto, ¿cuáles son las cuatro características básicas que debe tener un sistema de desarrollo de nuevos servicios?",
              "opciones": [
                "Creativo, flexible, informal y espontáneo.",
                "Objetivo, preciso, basado en hechos y metódico.",
                "Rápido, económico, individual y descentralizado.",
                "General, teórico, intuitivo y flexible."
              ],
              "respuesta": "Objetivo, preciso, basado en hechos y metódico.",
              "explicacion": "El sistema de desarrollo de nuevos servicios debe ser objetivo, preciso, basado en hechos y metódico."
            },
            {
              "enunciado": "En la herramienta de diseño de servicios conocida como Service Blueprint (Esquema del servicio), se mapean visualmente los puntos de contacto del cliente, los procesos visibles e invisibles y ______.",
              "opciones": [
                "La estructura de costos y el margen por servicio.",
                "El organigrama formal de la empresa.",
                "La evidencia física o tangible del servicio.",
                "El plan de marketing y la política de precios."
              ],
              "respuesta": "La evidencia física o tangible del servicio.",
              "explicacion": "El Service Blueprint mapea los puntos de contacto del cliente, los procesos visibles e invisibles y la evidencia física o tangible del servicio."
            },
            {
              "enunciado": "Un punto situado por encima de la frontera de posibilidades de producción se considera ______.",
              "opciones": [
                "Eficiente y alcanzable",
                "Inalcanzable",
                "Ineficiente pero alcanzable",
                "De pleno empleo"
              ],
              "respuesta": "Inalcanzable",
              "explicacion": "Los puntos por encima de la FPP son inalcanzables con los recursos y la tecnología actuales; los puntos sobre la curva son eficientes."
            },
            {
              "enunciado": "Clasificá cada costo de un restaurante: salario mensual fijo del chef; compra de carne y verduras; servicio de internet del restaurante; comisiones por pagos con tarjeta proporcionales a las ventas.",
              "opciones": [
                "Fijo; Variable; Fijo; Variable",
                "Variable; Variable; Fijo; Fijo",
                "Fijo; Fijo; Variable; Variable",
                "Variable; Fijo; Fijo; Variable"
              ],
              "respuesta": "Fijo; Variable; Fijo; Variable",
              "explicacion": "El salario mensual fijo del chef y el servicio de internet no dependen del volumen (fijos); la compra de carne y verduras y las comisiones por ventas sí (variables)."
            }
          ]
        }
      ]
    }
    """;
}
