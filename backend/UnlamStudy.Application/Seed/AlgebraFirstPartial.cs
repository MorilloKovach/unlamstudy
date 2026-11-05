using System.Text.Json.Nodes;

namespace UnlamStudy.Application.Seed;

/// <summary>
/// Práctica del primer parcial de Álgebra y Geometría Analítica I (<c>03627</c>) en el formato
/// "de desarrollo": 4 ejercicios con incisos, el desarrollo paso a paso de cada inciso y su
/// respuesta final, para revelar de a poco y autoevaluar (unidades 1 y 2: vectores, rectas y
/// planos, matrices, determinantes y sistemas).
/// </summary>
public static class AlgebraFirstPartial
{
    public const string SubjectCode = "03627";

    public const string Title = "Primer parcial — Ejercicios de desarrollo";

    private const string Description =
        "Cuatro ejercicios de desarrollo del primer parcial (vectores, matrices, determinantes y " +
        "sistemas). Resolvé cada inciso en papel, mirá el desarrollo paso a paso, compará con la " +
        "respuesta final y autoevalúate.";

    /// <summary>JSON del examen en el formato de ejercicios con incisos, pasos y respuesta final.</summary>
    public static string JsonDocument { get; } = BuildJson();

    private static string BuildJson()
    {
        var exercises = new JsonArray();
        exercises.Add(BuildExercise(
            1,
            """Sean los vectores de $\mathbb{R}^3$ $\vec{u} = (2, -1, -2)$ y $\vec{v} = (k - 1, -k, -2)$.""",
            ("a",
                """Hallar $k \in \mathbb{R}$ para que $\left\|\operatorname{proj}_{\vec{v}} \vec{u}\right\| = \dfrac{4}{3}$.""",
                new[]
                {
                    """Se usa la fórmula de la norma de la proyección ortogonal de $\vec{u}$ sobre $\vec{v}$: $\left\|\operatorname{proj}_{\vec{v}} \vec{u}\right\| = \dfrac{|\vec{u} \cdot \vec{v}|}{\|\vec{v}\|}$.""",
                    """Se calcula el producto escalar: $\vec{u} \cdot \vec{v} = 2(k - 1) + (-1)(-k) + (-2)(-2) = 2k - 2 + k + 4 = 3k + 2$.""",
                    """Se determina la norma de $\vec{v}$: $\|\vec{v}\| = \sqrt{(k - 1)^2 + (-k)^2 + (-2)^2} = \sqrt{k^2 - 2k + 1 + k^2 + 4} = \sqrt{2k^2 - 2k + 5}$.""",
                    """Se plantea la condición: $\dfrac{|3k + 2|}{\sqrt{2k^2 - 2k + 5}} = \dfrac{4}{3}$.""",
                    """Se eleva al cuadrado para eliminar el valor absoluto y la raíz: $9(3k + 2)^2 = 16(2k^2 - 2k + 5)$, es decir $81k^2 + 108k + 36 = 32k^2 - 32k + 80$.""",
                    """Se agrupan los términos: $49k^2 + 140k - 44 = 0$.""",
                    """Se aplica la resolvente: $\Delta = 140^2 - 4 \cdot 49 \cdot (-44) = 28224$ y $\sqrt{\Delta} = 168$, entonces $k = \dfrac{-140 \pm 168}{98}$: $k_1 = \dfrac{28}{98} = \dfrac{2}{7}$ y $k_2 = \dfrac{-308}{98} = -\dfrac{22}{7}$."""
                },
                """$k = \dfrac{2}{7}$ o $k = -\dfrac{22}{7}$ (ambos valores verifican la igualdad)"""),
            ("b",
                """Para $k = -1$, hallar $\|\vec{w}\|$ si se sabe que $(\vec{w} - 2\vec{v})$ es ortogonal a $(\vec{w} + 2\vec{v})$.""",
                new[]
                {
                    """Se sustituye $k = -1$ en la expresión de $\vec{v}$: $\vec{v} = (-1 - 1,\ -(-1),\ -2) = (-2, 1, -2)$.""",
                    """Se calcula su norma: $\|\vec{v}\| = \sqrt{(-2)^2 + 1^2 + (-2)^2} = \sqrt{9} = 3$.""",
                    """La ortogonalidad exige que el producto escalar sea cero: $(\vec{w} - 2\vec{v}) \cdot (\vec{w} + 2\vec{v}) = 0$.""",
                    """Se distribuye: $\vec{w} \cdot \vec{w} + 2(\vec{w} \cdot \vec{v}) - 2(\vec{v} \cdot \vec{w}) - 4(\vec{v} \cdot \vec{v}) = 0$. Como el producto escalar es conmutativo, los términos cruzados se cancelan: $\|\vec{w}\|^2 - 4\|\vec{v}\|^2 = 0$, es decir $\|\vec{w}\| = 2\|\vec{v}\|$.""",
                    """Se reemplaza $\|\vec{v}\| = 3$: $\|\vec{w}\|^2 = 4 \cdot 3^2 = 36$.""",
                    """Como la norma es una cantidad no negativa: $\|\vec{w}\| = \sqrt{36} = 6$."""
                },
                """$\|\vec{w}\| = 6$""")));

        exercises.Add(BuildExercise(
            2,
            """Dados en $\mathbb{R}^3$ los puntos $A = (2, -1, 1)$, $B = (1, 0, 1)$ y $C = (4, -1, 2)$.""",
            ("a",
                """Hallar el área del triángulo $ABC$ y el ángulo con vértice en $A$.""",
                new[]
                {
                    """Se construyen los vectores con origen en $A$: $\overrightarrow{AB} = B - A = (-1, 1, 0)$ y $\overrightarrow{AC} = C - A = (2, 0, 1)$.""",
                    """Se calcula el producto vectorial: $\overrightarrow{AB} \times \overrightarrow{AC} = \begin{vmatrix} \vec{i} & \vec{j} & \vec{k} \\ -1 & 1 & 0 \\ 2 & 0 & 1 \end{vmatrix} = (1, 1, -2)$.""",
                    """Se determina la norma del producto vectorial: $\left\|\overrightarrow{AB} \times \overrightarrow{AC}\right\| = \sqrt{1^2 + 1^2 + (-2)^2} = \sqrt{6}$.""",
                    """El área del triángulo es la mitad de esa norma: $\text{Área}(ABC) = \dfrac{1}{2}\sqrt{6} = \dfrac{\sqrt{6}}{2}$.""",
                    """Para el ángulo con vértice en $A$: $\cos\alpha = \dfrac{\overrightarrow{AB} \cdot \overrightarrow{AC}}{\|\overrightarrow{AB}\| \, \|\overrightarrow{AC}\|}$.""",
                    """Se calcula $\overrightarrow{AB} \cdot \overrightarrow{AC} = (-1)(2) + (1)(0) + (0)(1) = -2$, con $\|\overrightarrow{AB}\| = \sqrt{2}$ y $\|\overrightarrow{AC}\| = \sqrt{5}$.""",
                    """Entonces $\cos\alpha = \dfrac{-2}{\sqrt{2}\,\sqrt{5}} = \dfrac{-2}{\sqrt{10}} = -\dfrac{\sqrt{10}}{5}$, de donde $\alpha = \arccos\left(-\dfrac{\sqrt{10}}{5}\right) \approx 129{,}23^\circ$, es decir $129^\circ 13' 53''$."""
                },
                """Área $= \dfrac{\sqrt{6}}{2}$; ángulo en $A$: $\alpha = \arccos\left(-\dfrac{\sqrt{10}}{5}\right) \approx 129^\circ 14'$"""),
            ("b",
                """Si $\vec{w} = (1, k - 2, -2)$, hallar $k \in \mathbb{R}$ para que el volumen del cuerpo generado por $\overrightarrow{AB}$, $\overrightarrow{AC}$ y $\vec{w}$ sea $3$.""",
                new[]
                {
                    """El volumen del cuerpo generado por los tres vectores es el valor absoluto del producto mixto: $V = \left|(\overrightarrow{AB} \times \overrightarrow{AC}) \cdot \vec{w}\right|$.""",
                    """Usando $\overrightarrow{AB} \times \overrightarrow{AC} = (1, 1, -2)$: $(\overrightarrow{AB} \times \overrightarrow{AC}) \cdot \vec{w} = 1 \cdot 1 + 1 \cdot (k - 2) + (-2)(-2) = 1 + k - 2 + 4 = k + 3$.""",
                    """Se plantea la ecuación del volumen: $|k + 3| = 3$.""",
                    """Se abren los dos casos del valor absoluto: $k + 3 = 3 \Rightarrow k = 0$, o $k + 3 = -3 \Rightarrow k = -6$."""
                },
                """$k = 0$ o $k = -6$""")));

        exercises.Add(BuildExercise(
            3,
            """Sean las matrices $A = \begin{pmatrix} 1 & 1 \\ 2 & -k \\ 0 & -1 \end{pmatrix}$ y $B = \begin{pmatrix} -1 & -1 & k \\ k & -1 & 2 \end{pmatrix}$, y $C = A \cdot B$.""",
            ("a",
                """Hallar $k \in \mathbb{R}$ para que exista la inversa de $B \cdot A$.""",
                new[]
                {
                    """Se calcula $B \cdot A$ (es de orden $2 \times 2$ porque $B$ es $2 \times 3$ y $A$ es $3 \times 2$). Fila 1: $(-1)(1) + (-1)(2) + k \cdot 0 = -3$ y $(-1)(1) + (-1)(-k) + k(-1) = -1 + k - k = -1$.""",
                    """Fila 2: $k(1) + (-1)(2) + 2 \cdot 0 = k - 2$ y $k(1) + (-1)(-k) + 2(-1) = 2k - 2$. Así, $B \cdot A = \begin{pmatrix} -3 & -1 \\ k - 2 & 2k - 2 \end{pmatrix}$.""",
                    """Se calcula el determinante: $\det(B \cdot A) = (-3)(2k - 2) - (-1)(k - 2) = -6k + 6 + k - 2 = -5k + 4$.""",
                    """Existe la inversa si y solo si el determinante es distinto de cero: $-5k + 4 \neq 0 \Rightarrow k \neq \dfrac{4}{5}$."""
                },
                """$k \in \mathbb{R} \setminus \left\{\dfrac{4}{5}\right\}$"""),
            ("b",
                """Dado el sistema $C \cdot X = \begin{pmatrix} 2 \\ 1 \\ -1 \end{pmatrix}$. Para $k = 1$, clasificarlo aplicando el teorema de Rouché-Frobenius y escribir su conjunto solución.""",
                new[]
                {
                    """Para $k = 1$: $A = \begin{pmatrix} 1 & 1 \\ 2 & -1 \\ 0 & -1 \end{pmatrix}$ y $B = \begin{pmatrix} -1 & -1 & 1 \\ 1 & -1 & 2 \end{pmatrix}$.""",
                    """Se calcula $C = A \cdot B$ (de orden $3 \times 3$): $C = \begin{pmatrix} 0 & -2 & 3 \\ -3 & -1 & 0 \\ -1 & 1 & -2 \end{pmatrix}$.""",
                    """Se arma la matriz ampliada: $M = (C \mid b) = \left(\begin{array}{ccc|c} 0 & -2 & 3 & 2 \\ -3 & -1 & 0 & 1 \\ -1 & 1 & -2 & -1 \end{array}\right)$.""",
                    """Se triangula por eliminación gaussiana ($F_1 \leftrightarrow F_3$, $F_1 \to -F_1$, $F_2 \to F_2 + 3F_1$, $F_2 \to \dfrac{1}{2}F_2$ y $F_3 \to F_3 - F_2$): $\left(\begin{array}{ccc|c} 1 & -1 & 2 & 1 \\ 0 & -2 & 3 & 2 \\ 0 & 0 & 0 & 0 \end{array}\right)$.""",
                    """Teorema de Rouché-Frobenius: $\operatorname{rg}(C) = 2$ y $\operatorname{rg}(M) = 2$. Como coinciden y son menores que la cantidad de incógnitas ($3$), el sistema es compatible indeterminado con un grado de libertad.""",
                    """Con $z = t$ ($t \in \mathbb{R}$): de $F_2$, $-2y + 3t = 2 \Rightarrow y = \dfrac{3t - 2}{2}$; de $F_1$, $x - y + 2t = 1 \Rightarrow x = y - 2t + 1 = \dfrac{3t - 2}{2} - 2t + 1 = -\dfrac{t}{2}$."""
                },
                """Sistema compatible indeterminado. $S = \left\{\left(-\dfrac{t}{2},\ \dfrac{3t - 2}{2},\ t\right) : t \in \mathbb{R}\right\}$""")));

        exercises.Add(BuildExercise(
            4,
            """Sean $A, M \in \mathbb{R}^{4 \times 4}$ tal que $A = \begin{pmatrix} -1 & -2 & 0 & 2 \\ 1 & 2 & 0 & -1 \\ -1 & 0 & 1 & 1 \\ 0 & -2 & 1 & 0 \end{pmatrix}$, $M = (C_1, C_2, C_3, C_4)$ y $\det(M) = \dfrac{2}{3}$.""",
            ("a",
                """Calcular, usando un mix entre el desarrollo de Laplace y propiedades, el $\det(A)$. ¿Existe $A^{-1}$?""",
                new[]
                {
                    """Se aplica la operación elemental de fila $F_4 \to F_4 - F_3$, que no cambia el determinante: la nueva $F_4$ es $(0, -2, 1, 0) - (-1, 0, 1, 1) = (1, -2, 0, -1)$.""",
                    """En la matriz resultante, la columna 3 tiene ceros en todas sus entradas salvo en la posición $a_{33} = 1$.""",
                    """Se desarrolla por Laplace en la columna 3: $\det(A) = 1 \cdot (-1)^{3+3} \cdot \det(M_{33})$, donde $M_{33} = \begin{pmatrix} -1 & -2 & 2 \\ 1 & 2 & -1 \\ 1 & -2 & -1 \end{pmatrix}$.""",
                    """Para calcular $\det(M_{33})$ se aplica $F_2 \to F_2 + F_1$: la segunda fila queda $(0, 0, 1)$.""",
                    """Se desarrolla por Laplace en esa fila: $\det(M_{33}) = 1 \cdot (-1)^{2+3} \cdot \begin{vmatrix} -1 & -2 \\ 1 & -2 \end{vmatrix} = -1 \cdot \left((-1)(-2) - (-2)(1)\right) = -1 \cdot 4 = -4$.""",
                    """Entonces $\det(A) = 1 \cdot (-4) = -4$.""",
                    """Como $\det(A) = -4 \neq 0$, la matriz es no singular: sí existe $A^{-1}$."""
                },
                """$\det(A) = -4$. Sí, existe $A^{-1}$ porque $\det(A) \neq 0$"""),
            ("b",
                """Usando propiedades, hallar $\det(N)$, siendo $N = (2C_4 + C_2 - C_3,\ C_1,\ 3C_4)$.""",
                new[]
                {
                    """Las columnas de $N$ se generan a partir de combinaciones lineales de $C_1$, $C_4$ y $C_2 - C_3$.""",
                    """Por lo tanto, están contenidas en un subespacio de dimensión a lo sumo $3$ de $\mathbb{R}^4$.""",
                    """Si las columnas de una matriz de $4 \times 4$ están en un subespacio de dimensión menor que $4$, su rango es menor que $4$: son linealmente dependientes.""",
                    """Por la propiedad fundamental de los determinantes, una matriz con columnas linealmente dependientes tiene determinante nulo: $\det(N) = 0$."""
                },
                """$\det(N) = 0$""")));

        var root = new JsonObject
        {
            ["evaluacion"] = Title,
            ["descripcion"] = Description,
            ["tipo"] = "parcial_1",
            ["modelo"] = 1,
            ["ejercicios"] = exercises
        };

        return root.ToJsonString();
    }

    private static JsonObject BuildExercise(
        int number,
        string statement,
        params (string Inciso, string Description, string[] Steps, string Answer)[] incisos)
    {
        var items = new JsonArray();

        foreach (var (inciso, description, steps, answer) in incisos)
        {
            items.Add(new JsonObject
            {
                ["inciso"] = inciso,
                ["descripcion"] = description,
                ["pasos"] = new JsonArray(steps.Select(step => (JsonNode)step).ToArray()),
                ["respuesta_final"] = answer
            });
        }

        return new JsonObject
        {
            ["numero"] = number,
            ["enunciado"] = statement,
            // 2 puntos por inciso: la autoevaluación "Más o menos" acredita la mitad (1 punto).
            ["puntos"] = 2,
            ["incisos"] = items
        };
    }
}
