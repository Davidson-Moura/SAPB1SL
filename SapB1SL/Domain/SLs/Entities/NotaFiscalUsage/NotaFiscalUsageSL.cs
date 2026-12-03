using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.NotaFiscalUsage
{
    /// <summary>
    /// SAP EntityType "NotaFiscalUsage" (recurso "NotaFiscalUsage" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class NotaFiscalUsageSL
    {
        public int? ID { get; set; }
        public string? Usage { get; set; }
        public string? IncomingInStateCFOPCode { get; set; }
        public string? IncomingOutStateCFOPCode { get; set; }
        public string? IncomingImportCFOPCode { get; set; }
        public string? OutgoingInStateCFOPCode { get; set; }
        public string? OutgoingOutStateCFOPCode { get; set; }
        public string? OutgoingExportCFOPCode { get; set; }
        public string? Description { get; set; }
    }

    public class NotaFiscalUsageSLFilter : SAPB1SLFilterBase
    {
    }
}
