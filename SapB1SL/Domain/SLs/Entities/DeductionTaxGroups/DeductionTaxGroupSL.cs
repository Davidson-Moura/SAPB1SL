using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.DeductionTaxGroups
{
    /// <summary>
    /// SAP EntityType "DeductionTaxGroup" (recurso "DeductionTaxGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class DeductionTaxGroupSL
    {
        public int? GroupKey { get; set; }

        /// <summary>SAP BoDeductionTaxGroupCodeEnum.</summary>
        public string? GroupCode { get; set; }
        public string? GroupName { get; set; }
        public double? MaxRedin { get; set; }
        public string? GroupExtendedCode { get; set; }
    }

    public class DeductionTaxGroupSLFilter : SAPB1SLFilterBase
    {

    }
}
