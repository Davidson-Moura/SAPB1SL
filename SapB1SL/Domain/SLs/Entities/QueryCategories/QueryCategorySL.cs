using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.QueryCategories
{
    /// <summary>
    /// SAP EntityType "QueryCategory" (recurso "QueryCategories" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class QueryCategorySL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }
        public string? Permissions { get; set; }
    }

    public class QueryCategorySLFilter : SAPB1SLFilterBase
    {
    }
}
