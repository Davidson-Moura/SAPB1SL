using SapB1SL.Domain.Exceptions;

namespace SapB1SL.Domain.SLs.Queries
{
    /// <summary>Monta o valor de $orderby — uma lista de "Property asc"/"Property desc", na ordem em que forem adicionadas.</summary>
    public class SLOrderByBuilder
    {
        private readonly List<string> _clauses = new();

        public SLOrderByBuilder Asc(string property)
        {
            _clauses.Add($"{property} asc");
            return this;
        }

        public SLOrderByBuilder Desc(string property)
        {
            _clauses.Add($"{property} desc");
            return this;
        }

        /// <summary>Insere uma cláusula literal — escape hatch para o que não estiver coberto por Asc/Desc.</summary>
        public SLOrderByBuilder Raw(string clause)
        {
            _clauses.Add(clause);
            return this;
        }

        public string Build()
        {
            if (_clauses.Count == 0) throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.OrderbyMustHaveAtLeastOneClause);
            return string.Join(", ", _clauses);
        }

        public override string ToString() => Build();
    }
}
