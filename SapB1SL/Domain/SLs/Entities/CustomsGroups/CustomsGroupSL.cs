using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.CustomsGroups
{
    /// <summary>
    /// SAP EntityType "CustomsGroup" (recurso "CustomsGroups" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class CustomsGroupSL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }
        public string? Number { get; set; }
        public double? Customs { get; set; }
        public double? Purchase { get; set; }
        public double? Other { get; set; }
        public double? Total { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Locked { get; set; }
        public string? CustomsAllocationAccount { get; set; }
        public string? CustomsExpenseAccount { get; set; }
        public string? PortAddress { get; set; }
        public string? PortState { get; set; }
    }

    public class CustomsGroupSLFilter : SAPB1SLFilterBase
    {
    }
}
