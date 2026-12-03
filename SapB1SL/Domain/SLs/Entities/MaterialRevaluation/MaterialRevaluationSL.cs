using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.MaterialRevaluation
{
    /// <summary>
    /// SAP EntityType "MaterialRevaluation" (recurso "MaterialRevaluation" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: MaterialRevaluationLine, MaterialRevaluationDocumentReferences.
    /// </summary>
    public class MaterialRevaluationSL
    {
        public int? DocNum { get; set; }
        public DateTime? DocDate { get; set; }
        public string? Reference1 { get; set; }
        public string? Reference2 { get; set; }
        public string? Comments { get; set; }
        public string? JournalMemo { get; set; }
        public TimeSpan? DocTime { get; set; }
        public int? Series { get; set; }
        public DateTime? TaxDate { get; set; }
        public int? DocEntry { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? TransNum { get; set; }
        public string? RevalType { get; set; }
        public string? RevaluationIncomeAccount { get; set; }
        public string? RevaluationExpenseAccount { get; set; }
        public string? DataSource { get; set; }
        public int? UserSignature { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? InflationRevaluation { get; set; }
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
    }

    public class MaterialRevaluationSLFilter : SAPB1SLFilterBase
    {

    }
}
