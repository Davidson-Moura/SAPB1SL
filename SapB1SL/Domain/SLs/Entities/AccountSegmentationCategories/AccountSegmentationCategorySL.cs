using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.AccountSegmentationCategories
{
    /// <summary>
    /// SAP EntityType "AccountSegmentationCategory" (recurso "AccountSegmentationCategories" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class AccountSegmentationCategorySL
    {
        public int? SegmentID { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? ShortName { get; set; }
    }

    public class AccountSegmentationCategorySLFilter : SAPB1SLFilterBase
    {
    }
}
