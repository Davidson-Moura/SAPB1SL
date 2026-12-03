using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Manufacturers
{
    /// <summary>
    /// SAP EntityType "Manufacturer" (recurso "Manufacturers" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ManufacturerSL
    {
        public int? Code { get; set; }
        public string? ManufacturerName { get; set; }
    }
    public class ManufacturerSLFilter : SAPB1SLFilterBase
    {

    }
}
