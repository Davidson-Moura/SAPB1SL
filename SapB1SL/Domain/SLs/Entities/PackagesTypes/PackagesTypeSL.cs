using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.PackagesTypes
{
    /// <summary>
    /// SAP EntityType "PackagesType" (recurso "PackagesTypes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class PackagesTypeSL
    {
        public string? Type { get; set; }
        public int? Code { get; set; }
        public double? Length1 { get; set; }
        public int? Length1Unit { get; set; }
        public double? Length2 { get; set; }
        public int? Length2Unit { get; set; }
        public double? Width1 { get; set; }
        public int? Width1Unit { get; set; }
        public double? Width2 { get; set; }
        public int? Width2Unit { get; set; }
        public double? Height1 { get; set; }
        public int? Height1Unit { get; set; }
        public double? Height2 { get; set; }
        public int? Height2Unit { get; set; }
        public double? Volume { get; set; }
        public int? VolumeUnit { get; set; }
        public double? Weight1 { get; set; }
        public int? Weight1Unit { get; set; }
        public double? Weight2 { get; set; }
        public int? Weight2Unit { get; set; }
    }

    public class PackagesTypeSLFilter : SAPB1SLFilterBase
    {
    }
}
