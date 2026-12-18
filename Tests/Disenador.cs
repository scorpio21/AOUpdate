using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AOUpdate.Tests;

/// <summary>
/// Lee un *.Designer.cs como estructura (Roslyn) en lugar de buscar líneas de texto (Issue #55).
/// Da igual el orden de las líneas, el «this.», los espacios o los comentarios: se pregunta por
/// controles, propiedades, padres y eventos. No crea ventanas ni necesita Windows Forms.
/// </summary>
internal sealed class Disenador
{
    /// <summary>Nombre con el que se identifica el propio formulario (propiedades sin control delante).</summary>
    internal const string Formulario = "";

    private readonly Dictionary<string, ControlDisenado> controles = new(StringComparer.Ordinal);

    private Disenador(string codigo)
    {
        var raiz = CSharpSyntaxTree.ParseText(codigo).GetRoot();

        // Controles: campos declarados en la clase parcial del diseñador.
        foreach (var campo in raiz.DescendantNodes().OfType<FieldDeclarationSyntax>())
            foreach (var variable in campo.Declaration.Variables)
                controles[variable.Identifier.ValueText] = new ControlDisenado(variable.Identifier.ValueText, Simple(campo.Declaration.Type));
        controles[Formulario] = new ControlDisenado(Formulario, "Form");

        var inicializar = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>()
            .Single(m => m.Identifier.ValueText == "InitializeComponent");
        foreach (var expresion in inicializar.DescendantNodes().OfType<ExpressionStatementSyntax>().Select(s => s.Expression))
        {
            switch (expresion)
            {
                case AssignmentExpressionSyntax asignacion when asignacion.IsKind(SyntaxKind.SimpleAssignmentExpression):
                {
                    var (control, miembro) = Separar(Cadena(asignacion.Left));
                    if (miembro.Length == 0)
                    {
                        // «btn = new Button();»: se anota el tipo con el que se crea (puede ser una subclase).
                        if (asignacion.Right is ObjectCreationExpressionSyntax creacion)
                            controles[control].Creado = Simple(creacion.Type);
                        break;
                    }
                    controles[control].Propiedades[miembro] = asignacion.Right;
                    break;
                }
                case AssignmentExpressionSyntax suscripcion when suscripcion.IsKind(SyntaxKind.AddAssignmentExpression):
                {
                    var (control, evento) = Separar(Cadena(suscripcion.Left));
                    controles[control].Eventos[evento] = Cadena(suscripcion.Right);
                    break;
                }
                case InvocationExpressionSyntax llamada when llamada.Expression is MemberAccessExpressionSyntax acceso:
                    Registrar(Separar(Cadena(acceso.Expression)), acceso.Name.Identifier.ValueText, llamada.ArgumentList.Arguments);
                    break;
            }
        }
    }

    /// <summary>Carga el diseñador copiado al compilar (ButtonFixtures/&lt;Formulario&gt;.Designer.txt).</summary>
    internal static Disenador Cargar(string formulario) =>
        Desde(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", formulario + ".Designer.txt")));

    internal static Disenador Desde(string codigo) => new(codigo);

    internal bool Existe(string nombre) => controles.ContainsKey(nombre);

    internal ControlDisenado Control(string nombre) =>
        controles.TryGetValue(nombre, out var control) ? control
            : throw new KeyNotFoundException("El diseñador no declara el control «" + nombre + "».");

    internal ControlDisenado Propio => controles[Formulario];

    /// <summary>Controles declarados en el diseñador (sin el propio formulario).</summary>
    internal IEnumerable<ControlDisenado> Controles => controles.Values.Where(c => c.Nombre != Formulario);

    private void Registrar((string Control, string Miembro) destino, string metodo, SeparatedSyntaxList<ArgumentSyntax> argumentos)
    {
        if (argumentos.Count == 0) return;
        // «panel.Controls.Add(hijo)», «tabla.Controls.Add(hijo, col, fila)» o «Controls.AddRange(new Control[] { … })».
        if (destino.Miembro == "Controls" && (metodo == "Add" || metodo == "AddRange"))
        {
            foreach (var hijo in Elementos(argumentos[0].Expression).Select(Cadena))
                if (controles.TryGetValue(hijo, out var control))
                {
                    control.Padre = destino.Control;
                    controles[destino.Control].Hijos.Add(hijo);
                }
            return;
        }
        // «combo.Items.AddRange(new object[] { "A", "B" })», «menu.Items.Add(opcion)» o
        // «menuHerramientas.DropDownItems.AddRange(new ToolStripItem[] { … })».
        if ((destino.Miembro == "Items" || destino.Miembro == "DropDownItems") && (metodo == "Add" || metodo == "AddRange"))
            foreach (var elemento in Elementos(argumentos[0].Expression))
                controles[destino.Control].Elementos.Add(Valor(elemento));
    }

    private static IEnumerable<ExpressionSyntax> Elementos(ExpressionSyntax argumento) => argumento switch
    {
        ArrayCreationExpressionSyntax { Initializer: { } init } => init.Expressions,
        ImplicitArrayCreationExpressionSyntax implicito => implicito.Initializer.Expressions,
        CollectionExpressionSyntax coleccion => coleccion.Elements.OfType<ExpressionElementSyntax>().Select(e => e.Expression),
        _ => new[] { argumento }
    };

    // «this.btn.FlatAppearance.BorderSize» → («btn», «FlatAppearance.BorderSize»); «this.ClientSize» → («», «ClientSize»).
    private (string Control, string Miembro) Separar(string ruta)
    {
        int punto = ruta.IndexOf('.');
        string primero = punto < 0 ? ruta : ruta[..punto];
        if (primero != Formulario && controles.ContainsKey(primero))
            return (primero, punto < 0 ? "" : ruta[(punto + 1)..]);
        return (Formulario, ruta);
    }

    /// <summary>Texto de una expresión sin «this.» ni espacios de formato.</summary>
    internal static string Cadena(ExpressionSyntax expresion)
    {
        string texto = expresion.WithoutTrivia().NormalizeWhitespace().ToString();
        while (texto.StartsWith("this.", StringComparison.Ordinal)) texto = texto[5..];
        return texto.Replace("(this.", "(").Replace(" this.", " ");
    }

    /// <summary>Valor legible: el texto de un literal de cadena, o la expresión normalizada.</summary>
    internal static string Valor(ExpressionSyntax expresion) =>
        expresion is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.StringLiteralExpression)
            ? literal.Token.ValueText
            : Cadena(expresion);

    private static string Simple(TypeSyntax tipo) => tipo switch
    {
        QualifiedNameSyntax q => q.Right.Identifier.ValueText,
        NullableTypeSyntax n => Simple(n.ElementType),
        _ => tipo.ToString()
    };
}

internal sealed class ControlDisenado
{
    internal ControlDisenado(string nombre, string tipo) { Nombre = nombre; Tipo = tipo; }

    internal string Nombre { get; }
    internal string Tipo { get; }
    /// <summary>Tipo usado en «new …()» al crear el control; null si el diseñador no lo crea.</summary>
    internal string? Creado { get; set; }
    internal string? Padre { get; set; }
    internal List<string> Hijos { get; } = new();
    internal List<string> Elementos { get; } = new();
    internal Dictionary<string, ExpressionSyntax> Propiedades { get; } = new(StringComparer.Ordinal);
    internal Dictionary<string, string> Eventos { get; } = new(StringComparer.Ordinal);

    /// <summary>Valor asignado a la propiedad (texto de un literal o expresión normalizada); null si no se asigna.</summary>
    internal string? Propiedad(string nombre) =>
        Propiedades.TryGetValue(nombre, out var valor) ? Disenador.Valor(valor) : null;

    /// <summary>Números de una propiedad como «new Size(100, 32)» → [100, 32].</summary>
    internal int[] Numeros(string nombre) =>
        Propiedades.TryGetValue(nombre, out var valor)
            ? valor.DescendantNodesAndSelf().OfType<LiteralExpressionSyntax>()
                .Where(l => l.IsKind(SyntaxKind.NumericLiteralExpression))
                .Select(l => Convert.ToInt32(l.Token.Value)).ToArray()
            : Array.Empty<int>();

    /// <summary>Método que atiende el evento; null si no hay suscripción.</summary>
    internal string? Evento(string nombre) => Eventos.TryGetValue(nombre, out var metodo) ? metodo : null;
}
