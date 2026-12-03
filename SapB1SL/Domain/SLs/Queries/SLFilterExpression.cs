namespace SapB1SL.Domain.SLs.Queries
{
    public struct SLQueryDefault
    {
        public const string Empty = "";
    }
    /// <summary>Operadores de comparação do $filter OData.</summary>
    public enum SLFilterOperator
    {
        Eq,
        Ne,
        Gt,
        Ge,
        Lt,
        Le
    }

    /// <summary>Operador lógico usado para combinar múltiplas condições de um $filter.</summary>
    public enum SLFilterConjunctionOperator
    {
        And,
        Or
    }

    /// <summary>
    /// Nó de uma expressão de $filter OData. Monte com os métodos estáticos (Compare/Function/And/
    /// Or/Not/Group/Raw) ou, mais comumente, através de SLFilterBuilder. Chame Render()/ToString()
    /// para obter o texto final da expressão.
    /// </summary>
    public abstract class SLFilterExpression
    {
        public abstract string Render();
        public override string ToString() => Render();

        public static SLFilterExpression Compare(string property, SLFilterOperator op, object? value) => new SLFilterComparison(property, op, value);

        public static SLFilterExpression Function(string functionName, params object?[] arguments) => new SLFilterFunction(functionName, arguments);

        /// <summary>contains(property, value) — suporte a substring (OData v4 / Service Layer mais recente).</summary>
        public static SLFilterExpression Contains(string property, string value) => Function("contains", SLODataValue.Property(property), value);

        public static SLFilterExpression StartsWith(string property, string value) => Function("startswith", SLODataValue.Property(property), value);

        public static SLFilterExpression EndsWith(string property, string value) => Function("endswith", SLODataValue.Property(property), value);

        /// <summary>substringof(value, property) — suporte a substring no estilo OData v2 (nota: argumentos na ordem valor, propriedade).</summary>
        public static SLFilterExpression SubstringOf(string property, string value) => Function("substringof", value, SLODataValue.Property(property));

        public static SLFilterExpression Not(SLFilterExpression inner) => new SLFilterNot(inner);

        public static SLFilterExpression Group(SLFilterExpression inner) => new SLFilterGroup(inner);

        /// <summary>Insere um trecho de $filter literal, sem qualquer formatação/validação — escape hatch para o que não estiver modelado aqui.</summary>
        public static SLFilterExpression Raw(string expression) => new SLFilterRaw(expression);

        public static SLFilterExpression And(params SLFilterExpression[] expressions) => new SLFilterConjunction(SLFilterConjunctionOperator.And, expressions);

        public static SLFilterExpression Or(params SLFilterExpression[] expressions) => new SLFilterConjunction(SLFilterConjunctionOperator.Or, expressions);

        public SLFilterExpression And(SLFilterExpression other) => And(this, other);

        public SLFilterExpression Or(SLFilterExpression other) => Or(this, other);
    }

    internal class SLFilterComparison : SLFilterExpression
    {
        private readonly string _property;
        private readonly SLFilterOperator _operator;
        private readonly object? _value;

        public SLFilterComparison(string property, SLFilterOperator op, object? value)
        {
            _property = property;
            _operator = op;
            _value = value;
        }

        public override string Render() => $"{_property} {Token(_operator)} {SLODataValue.Format(_value)}";

        private static string Token(SLFilterOperator op) => op switch
        {
            SLFilterOperator.Eq => "eq",
            SLFilterOperator.Ne => "ne",
            SLFilterOperator.Gt => "gt",
            SLFilterOperator.Ge => "ge",
            SLFilterOperator.Lt => "lt",
            SLFilterOperator.Le => "le",
            _ => throw new ArgumentOutOfRangeException(nameof(op)),
        };
    }

    internal class SLFilterFunction : SLFilterExpression
    {
        private readonly string _name;
        private readonly object?[] _arguments;

        public SLFilterFunction(string name, object?[] arguments)
        {
            _name = name;
            _arguments = arguments;
        }

        public override string Render() => $"{_name}({string.Join(", ", _arguments.Select(SLODataValue.Format))})";
    }

    internal class SLFilterNot : SLFilterExpression
    {
        private readonly SLFilterExpression _inner;
        public SLFilterNot(SLFilterExpression inner)
        {
            _inner = inner;
        }
        public override string Render() => $"not ({_inner.Render()})";
    }

    internal class SLFilterGroup : SLFilterExpression
    {
        private readonly SLFilterExpression _inner;
        public SLFilterGroup(SLFilterExpression inner)
        {
            _inner = inner;
        }
        public override string Render() => $"({_inner.Render()})";
    }

    internal class SLFilterRaw : SLFilterExpression
    {
        private readonly string _expression;
        public SLFilterRaw(string expression)
        {
            _expression = expression;
        }
        public override string Render() => _expression;
    }

    internal class SLFilterConjunction : SLFilterExpression
    {
        private readonly SLFilterConjunctionOperator _operator;
        private readonly SLFilterExpression[] _expressions;

        public SLFilterConjunction(SLFilterConjunctionOperator op, SLFilterExpression[] expressions)
        {
            if (expressions.Length == 0) throw new ArgumentException("É preciso ao menos uma expressão.", nameof(expressions));
            _operator = op;
            _expressions = expressions;
        }

        public override string Render()
        {
            var token = _operator == SLFilterConjunctionOperator.And ? "and" : "or";
            return string.Join($" {token} ", _expressions.Select(RenderChild));
        }

        // Uma conjunção/disjunção aninhada precisa de parênteses para não mudar de significado
        // (ex.: "a or (b and c)"); os demais tipos de nó já se bastam.
        private static string RenderChild(SLFilterExpression expression) =>
            expression is SLFilterConjunction or SLFilterNot ? $"({expression.Render()})" : expression.Render();
    }
}
