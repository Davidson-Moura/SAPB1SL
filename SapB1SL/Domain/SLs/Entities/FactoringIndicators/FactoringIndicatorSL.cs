using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.FactoringIndicators
{
    /// <summary>
    /// SAP EntityType "FactoringIndicator" (recurso "FactoringIndicators" da Service Layer).
    /// Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda:
    /// nenhuma.
    /// </summary>
    public class FactoringIndicatorSL
    {
        public string? IndicatorCode { get; set; }
        public string? IndicatorName { get; set; }
    }

    public class FactoringIndicatorSLFilter : SAPB1SLFilterBase
    {
    }
}
