using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Industries
{
    /// <summary>
    /// SAP EntityType "Industry" (recurso "Industries" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class IndustrySL
    {
        public string? IndustryDescription { get; set; }
        public string? IndustryName { get; set; }
        public int? IndustryCode { get; set; }
    }

    public class IndustrySLFilter : SAPB1SLFilterBase
    {

    }
}
