using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Queue
{
    /// <summary>
    /// SAP EntityType "Queue" (recurso "Queue" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: QueueMember.
    /// </summary>
    public class QueueSL
    {
        public string? QueueID { get; set; }
        public string? Description { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactive { get; set; }
        public int? QueueManager { get; set; }
        public string? QueueEmail { get; set; }
    }

    public class QueueSLFilter : SAPB1SLFilterBase
    {

    }
}
