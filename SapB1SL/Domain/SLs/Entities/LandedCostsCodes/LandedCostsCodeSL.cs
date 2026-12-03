using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.LandedCostsCodes
{
    /// <summary>
    /// SAP EntityType "LandedCostsCode" (recurso "LandedCostsCodes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class LandedCostsCodeSL
    {
        public string? Code { get; set; }
        public string? Name { get; set; }

        /// <summary>SAP BoAllocationByEnum.</summary>
        public string? AllocationBy { get; set; }

        public string? LandedCostsAllocationAccount { get; set; }
    }

    public class LandedCostsCodeSLFilter : SAPB1SLFilterBase
    {
    }
}
