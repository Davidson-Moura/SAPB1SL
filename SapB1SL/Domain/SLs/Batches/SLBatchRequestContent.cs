namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Resultado de ISLBatchRequestBuilder.Build(...): o texto multipart/mixed pronto para envio e
    /// o boundary externo usado para montar o cabeçalho Content-Type do POST para "$batch"
    /// (Content-Type: multipart/mixed;boundary={Boundary}).
    /// </summary>
    public class SLBatchRequestContent
    {
        /// <summary>Boundary externo, sem o prefixo "--" (ex.: "batch_3fa8...").</summary>
        public string Boundary { get; }

        /// <summary>Texto completo do corpo multipart/mixed, pronto para envio.</summary>
        public string Body { get; }

        /// <summary>O SLBatchRequest original a partir do qual este conteúdo foi gerado.</summary>
        public SLBatchRequest Request { get; }

        public SLBatchRequestContent(string boundary, string body, SLBatchRequest request)
        {
            Boundary = boundary;
            Body = body;
            Request = request;
        }
    }
}
