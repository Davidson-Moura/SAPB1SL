using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Counties
{
    /// <summary>
    /// SAP EntityType "County" (recurso "Counties" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class CountySL
    {
        public int? AbsId { get; set; }
        public string? Code { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? Name { get; set; }
        public string? IbgeCode { get; set; }
        public string? GiaCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TaxZone { get; set; }
    }

    public class CountySLFilter : SAPB1SLFilterBase
    {

    }
}
