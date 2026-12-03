using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.DunningLetters
{
    /// <summary>
    /// SAP EntityType "DunningLetter" (recurso "DunningLetters" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class DunningLetterSL
    {
        public string? FeeCurrency { get; set; }
        public int? RowNumber { get; set; }
        public string? LetterFormat { get; set; }
        public string? Effectiveafter { get; set; }
        public string? MinimumBalanceCurrency { get; set; }
        public double? Feeperletter { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CalcInterest { get; set; }
        public double? MinimumBalance { get; set; }
    }

    public class DunningLetterSLFilter : SAPB1SLFilterBase
    {

    }
}
