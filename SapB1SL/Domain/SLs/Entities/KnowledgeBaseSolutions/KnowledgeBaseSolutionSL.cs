using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.KnowledgeBaseSolutions
{
    /// <summary>
    /// SAP EntityType "KnowledgeBaseSolution" (recurso "KnowledgeBaseSolutions" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class KnowledgeBaseSolutionSL
    {
        public string? ItemCode { get; set; }
        public int? Status { get; set; }
        public int? Owner { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreationDate { get; set; }
        public int? LastUpdatedBy { get; set; }
        public DateTime? LastUpdateDate { get; set; }
        public string? Solution { get; set; }
        public string? Symptom { get; set; }
        public string? Cause { get; set; }
        public string? Description { get; set; }
        public int? SolutionCode { get; set; }
        public int? AttachmentEntry { get; set; }
    }

    public class KnowledgeBaseSolutionSLFilter : SAPB1SLFilterBase
    {
    }
}
