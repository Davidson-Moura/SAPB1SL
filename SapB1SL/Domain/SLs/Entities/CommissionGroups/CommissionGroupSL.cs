using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.CommissionGroups
{
    /// <summary>
    /// SAP EntityType "CommissionGroup" (recurso "CommissionGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class CommissionGroupSL
    {
        public int? CommissionGroupCode { get; set; }
        public string? CommissionGroupName { get; set; }
        public double? CommissionPercentage { get; set; }
    }

    public class CommissionGroupSLFilter : SAPB1SLFilterBase
    {
    }
}
