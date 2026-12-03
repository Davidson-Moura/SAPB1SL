using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.ClosingDateProcedure
{
    /// <summary>
    /// SAP EntityType "ClosingDateProcedure" (recurso "ClosingDateProcedure" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class ClosingDateProcedureSL
    {
        public int? ClosingDateNum { get; set; }
        public string? ClosingDateCode { get; set; }

        /// <summary>SAP BoClosingDateProcedureBaseDateEnum.</summary>
        public string? BaselineDate { get; set; }

        /// <summary>SAP BoClosingDateProcedureDueMonthEnum.</summary>
        public string? DueMonth { get; set; }

        public int? ExtraMonth { get; set; }
        public int? ExtraDay { get; set; }
    }

    public class ClosingDateProcedureSLFilter : SAPB1SLFilterBase
    {
    }
}
