using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ShippingTypes
{
    /// <summary>
    /// SAP EntityType "ShippingType" (recurso "ShippingTypes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ShippingTypeSL
    {
        public int? Code { get; set; }
        public string? Name { get; set; }
        public string? Website { get; set; }
    }

    public class ShippingTypeSLFilter : SAPB1SLFilterBase
    {
    }
}
