using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesForecast
{
    /// <summary>
    /// SAP EntityType "SalesForecast" (recurso "SalesForecast" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: SalesForecastLine.
    /// </summary>
    public class SalesForecastSL
    {
        public DateTime? ForecastStartDate { get; set; }
        public DateTime? ForecastEndDate { get; set; }
        public string? ForecastCode { get; set; }
        public string? ForecastName { get; set; }
        public int? Numerator { get; set; }

        /// <summary>SAP BoForecastViewType.</summary>
        public string? View { get; set; }
    }

    public class SalesForecastSLFilter : SAPB1SLFilterBase
    {

    }
}
