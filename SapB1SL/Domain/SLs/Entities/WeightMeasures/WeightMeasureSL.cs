using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.WeightMeasures
{
    /// <summary>
    /// SAP EntityType "WeightMeasure" (recurso "WeightMeasures" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class WeightMeasureSL
    {
        public int? UnitCode { get; set; }
        public string? UnitDisplay { get; set; }
        public string? UnitName { get; set; }
        public double? UnitWeightinmg { get; set; }
    }

    public class WeightMeasureSLFilter : SAPB1SLFilterBase
    {
    }
}
