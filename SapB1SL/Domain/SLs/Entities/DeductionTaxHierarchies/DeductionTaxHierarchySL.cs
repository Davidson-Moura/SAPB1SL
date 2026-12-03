using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.DeductionTaxHierarchies
{
    /// <summary>
    /// SAP EntityType "DeductionTaxHierarchy" (recurso "DeductionTaxHierarchies" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: DeductionTaxHierarchies_Line.
    /// </summary>
    public class DeductionTaxHierarchySL
    {
        public int? AbsEntry { get; set; }
        public string? BPCode { get; set; }
        public string? HierarchyCode { get; set; }
        public string? HierarchyName { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }
        public double? DeductionPercent { get; set; }
        public double? MaximumTotal { get; set; }
        public DateTime? LastUpdated { get; set; }
    }
    public class DeductionTaxHierarchySLFilter : SAPB1SLFilterBase
    {

    }
}
