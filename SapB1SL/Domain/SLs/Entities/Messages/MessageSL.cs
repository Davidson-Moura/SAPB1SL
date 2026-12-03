using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Messages
{
    /// <summary>
    /// SAP EntityType "Message" (recurso "Messages" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: MessageDataColumn, Recipient.
    /// </summary>
    public class MessageSL
    {
        public int? Code { get; set; }
        public int? User { get; set; }

        /// <summary>SAP BoMsgPriorities.</summary>
        public string? Priority { get; set; }

        public string? Subject { get; set; }
        public string? Text { get; set; }
        public int? Attachment { get; set; }
    }

    public class MessageSLFilter : SAPB1SLFilterBase
    {
    }
}
