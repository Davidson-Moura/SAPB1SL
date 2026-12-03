using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.BPFiscalRegistryID
{
    /// <summary>
    /// SAP EntityType "BPFiscalRegistryID" (recurso "BPFiscalRegistryID" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class BPFiscalRegistryIDSL
    {
        public int? Numerator { get; set; }
        public string? CNAECode { get; set; }
        public string? Description { get; set; }
    }

    public class BPFiscalRegistryIDSLFilter : SAPB1SLFilterBase
    {
    }
}
