using SapB1SL.Domain.Exceptions;

namespace SapB1SL.Domain.SLs.Queries
{
    /// <summary>Funções de agregação suportadas em aggregate(...) dentro de um $apply.</summary>
    public enum SLAggregateFunction
    {
        Sum,
        Average,
        Min,
        Max,
        CountDistinct
    }

    /// <summary>Uma cláusula de aggregate(...): "Property with sum as Alias".</summary>
    public class SLAggregateExpression
    {
        public string Property { get; }
        public SLAggregateFunction Function { get; }
        public string Alias { get; }

        public SLAggregateExpression(string property, SLAggregateFunction function, string alias)
        {
            Property = property;
            Function = function;
            Alias = alias;
        }

        public string Render() => $"{Property} with {Token(Function)} as {Alias}";

        private static string Token(SLAggregateFunction function) => function switch
        {
            SLAggregateFunction.Sum => "sum",
            SLAggregateFunction.Average => "average",
            SLAggregateFunction.Min => "min",
            SLAggregateFunction.Max => "max",
            SLAggregateFunction.CountDistinct => "countdistinct",
            _ => throw new ArgumentOutOfRangeException(nameof(function)),
        };
    }

    /// <summary>Monta a lista de cláusulas de um aggregate(...).</summary>
    public class SLAggregateBuilder
    {
        private readonly List<SLAggregateExpression> _aggregates = new();

        public SLAggregateBuilder Sum(string property, string alias) => Add(property, SLAggregateFunction.Sum, alias);
        public SLAggregateBuilder Average(string property, string alias) => Add(property, SLAggregateFunction.Average, alias);
        public SLAggregateBuilder Min(string property, string alias) => Add(property, SLAggregateFunction.Min, alias);
        public SLAggregateBuilder Max(string property, string alias) => Add(property, SLAggregateFunction.Max, alias);
        public SLAggregateBuilder CountDistinct(string property, string alias) => Add(property, SLAggregateFunction.CountDistinct, alias);

        private SLAggregateBuilder Add(string property, SLAggregateFunction function, string alias)
        {
            _aggregates.Add(new SLAggregateExpression(property, function, alias));
            return this;
        }

        public SLAggregateExpression[] Build()
        {
            if (_aggregates.Count == 0) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.AggregateRequiresAtLeastOneClause);
            return _aggregates.ToArray();
        }
    }

    /// <summary>
    /// Monta o valor de $apply — uma cadeia de transformações OData ("filter(...)/groupby(...)/
    /// aggregate(...)/compute(...)"), na ordem em que forem adicionadas, unidas por "/".
    /// </summary>
    public class SLApplyBuilder
    {
        private readonly List<string> _transformations = new();

        public SLApplyBuilder Filter(SLFilterExpression expression)
        {
            _transformations.Add($"filter({expression.Render()})");
            return this;
        }

        public SLApplyBuilder Filter(Action<SLFilterBuilder> configure)
        {
            var builder = new SLFilterBuilder();
            configure(builder);
            return Filter(builder.Build());
        }

        public SLApplyBuilder Aggregate(Action<SLAggregateBuilder> configure)
        {
            var builder = new SLAggregateBuilder();
            configure(builder);
            _transformations.Add($"aggregate({string.Join(", ", builder.Build().Select(a => a.Render()))})");
            return this;
        }

        /// <summary>groupby((prop1,prop2)) — sem agregação, apenas agrupamento/distinct das propriedades informadas.</summary>
        public SLApplyBuilder GroupBy(params string[] properties)
        {
            _transformations.Add($"groupby(({string.Join(",", properties)}))");
            return this;
        }

        /// <summary>groupby((prop1,prop2), aggregate(...)).</summary>
        public SLApplyBuilder GroupBy(IEnumerable<string> properties, Action<SLAggregateBuilder> aggregateConfigure)
        {
            var aggregateBuilder = new SLAggregateBuilder();
            aggregateConfigure(aggregateBuilder);
            var aggregatesRendered = string.Join(", ", aggregateBuilder.Build().Select(a => a.Render()));
            _transformations.Add($"groupby(({string.Join(",", properties)}), aggregate({aggregatesRendered}))");
            return this;
        }

        /// <summary>compute(expression as Alias) — adiciona uma propriedade calculada ao conjunto de resultados.</summary>
        public SLApplyBuilder Compute(string expression, string alias)
        {
            _transformations.Add($"compute({expression} as {alias})");
            return this;
        }

        /// <summary>Insere uma transformação literal — escape hatch para qualquer recurso de $apply não modelado aqui (topcount, topsum, expand, concat...).</summary>
        public SLApplyBuilder Raw(string transformation)
        {
            _transformations.Add(transformation);
            return this;
        }

        public string Build()
        {
            if (_transformations.Count == 0) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.ApplyMustHaveAtLeastOneTransformation);
            return string.Join("/", _transformations);
        }

        public override string ToString() => Build();
    }
}
