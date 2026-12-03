using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.NotaFiscalCST
{
    /// <summary>
    /// SAP EntityType "NotaFiscalCST" (recurso "NotaFiscalCST" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class NotaFiscalCSTSL
    {
        public int? ID { get; set; }
        public string? Code { get; set; }
        public string? Situation { get; set; }
        public int? TaxCategory { get; set; }
        public string? CSTCodeOutgoing { get; set; }
        public string? DescriptionOutgoing { get; set; }
    }

    public class NotaFiscalCSTSLFilter : SAPB1SLFilterBase
    {
    }
}
