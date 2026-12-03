using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ItemProperties
{
    /// <summary>
    /// SAP EntityType "ItemProperty" (recurso "ItemProperties" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ItemPropertySL
    {
        public int? Number { get; set; }
        public string? PropertyName { get; set; }
    }
    public class ItemPropertySLFilter : SAPB1SLFilterBase
    {

    }
}
