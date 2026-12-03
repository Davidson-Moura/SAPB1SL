using SapB1SL.Domain.Exceptions;

namespace SapB1SL.Domain.SLs.Queries
{
    /// <summary>
    /// Monta uma expressão de $filter passo a passo. Todas as condições adicionadas em um mesmo
    /// SLFilterBuilder são combinadas pelo mesmo operador lógico (And por padrão); para misturar
    /// and/or use WhereGroup para aninhar um sub-filtro entre parênteses.
    /// </summary>
    public class SLFilterBuilder
    {
        private readonly List<SLFilterExpression> _expressions = new();
        private readonly SLFilterConjunctionOperator _operator;

        public SLFilterBuilder(SLFilterConjunctionOperator conjunctionOperator = SLFilterConjunctionOperator.And)
        {
            _operator = conjunctionOperator;
        }

        public SLFilterBuilder Where(string property, SLFilterOperator op, object? value)
        {
            _expressions.Add(SLFilterExpression.Compare(property, op, value));
            return this;
        }

        public SLFilterBuilder WhereContains(string property, string value)
        {
            _expressions.Add(SLFilterExpression.Contains(property, value));
            return this;
        }

        public SLFilterBuilder WhereStartsWith(string property, string value)
        {
            _expressions.Add(SLFilterExpression.StartsWith(property, value));
            return this;
        }

        public SLFilterBuilder WhereEndsWith(string property, string value)
        {
            _expressions.Add(SLFilterExpression.EndsWith(property, value));
            return this;
        }

        public SLFilterBuilder WhereSubstringOf(string property, string value)
        {
            _expressions.Add(SLFilterExpression.SubstringOf(property, value));
            return this;
        }

        public SLFilterBuilder WhereNot(Action<SLFilterBuilder> configure)
        {
            _expressions.Add(SLFilterExpression.Not(BuildSubFilter(configure, SLFilterConjunctionOperator.And)));
            return this;
        }

        /// <summary>Adiciona um sub-filtro entre parênteses (ex.: para misturar and/or: A and (B or C)).</summary>
        public SLFilterBuilder WhereGroup(Action<SLFilterBuilder> configure, SLFilterConjunctionOperator groupOperator = SLFilterConjunctionOperator.And)
        {
            _expressions.Add(SLFilterExpression.Group(BuildSubFilter(configure, groupOperator)));
            return this;
        }

        /// <summary>Insere um trecho de $filter literal, sem qualquer formatação/validação — escape hatch para o que não estiver modelado aqui.</summary>
        public SLFilterBuilder WhereRaw(string expression)
        {
            _expressions.Add(SLFilterExpression.Raw(expression));
            return this;
        }

        public SLFilterExpression Build()
        {
            if (_expressions.Count == 0) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.TheFilterMustHaveAtLeastOneCondition);
            return _expressions.Count == 1 ? _expressions[0] : new SLFilterConjunction(_operator, _expressions.ToArray());
        }

        public override string ToString() => Build().Render();

        private static SLFilterExpression BuildSubFilter(Action<SLFilterBuilder> configure, SLFilterConjunctionOperator conjunctionOperator)
        {
            var builder = new SLFilterBuilder(conjunctionOperator);
            configure(builder);
            return builder.Build();
        }
    }
}
