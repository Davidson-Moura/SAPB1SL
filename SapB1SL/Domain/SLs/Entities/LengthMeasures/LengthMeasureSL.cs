using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.LengthMeasures
{
    /// <summary>
    /// SAP EntityType "LengthMeasure" (recurso "LengthMeasures" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class LengthMeasureSL
    {
        public int? UnitCode { get; set; }
        public string? UnitDisplay { get; set; }
        public string? UnitName { get; set; }
        public string? UnitCodeforQuantityDisplay { get; set; }
        public double? UnitLengthinmm { get; set; }
    }

    public class LengthMeasureSLFilter : SAPB1SLFilterBase
    {
    }
}
