using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.StockTakings
{
    /// <summary>
    /// SAP EntityType "StockTaking" (recurso "StockTakings" da Service Layer). Fidelidade total às
    /// propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas ainda: nenhuma.
    /// </summary>
    public class StockTakingSL
    {
        public string? ItemCode { get; set; }
        public string? WarehouseCode { get; set; }
        public double? Counted { get; set; }
    }

    public class StockTakingSLFilter : SAPB1SLFilterBase
    {
    }
}
