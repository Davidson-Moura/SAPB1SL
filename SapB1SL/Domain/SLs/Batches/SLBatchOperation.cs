using System.Net.Http;
using SapB1SL.Domain.SLs.Queries;

namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Uma requisição HTTP individual dentro de um batch da Service Layer — qualquer combinação de
    /// Method + path OData (ex.: GET "Orders", POST "JournalEntries", PATCH "Items('A0001')"). Pode
    /// ser adicionada avulsa a um SLBatchRequest (não-transacional, tipicamente GET) ou a um
    /// SLBatchChangeset (transacional).
    /// </summary>
    public class SLBatchOperation : ISLBatchRequestPart
    {
        public HttpMethod Method { get; set; }

        /// <summary>Path relativo à Service Layer, ex.: "Orders", "Orders(123)", "Items?$filter=..." — resolvido a partir do SLODataQuery passado ao construtor.</summary>
        public string Path { get; set; }

        /// <summary>Corpo a serializar como JSON no envio; null para métodos sem corpo (GET/DELETE).</summary>
        public object? Body { get; set; }

        /// <summary>
        /// Cabeçalhos da sub-requisição, além do "Content-Type: application/json" adicionado
        /// automaticamente quando há Body (a menos que o próprio chamador já tenha definido um
        /// Content-Type). Ex.: "B1S-ReplaceCollectionsOnPatch", "Prefer".
        /// </summary>
        public Dictionary<string, string> Headers { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Content-ID da sub-requisição — só é relevante dentro de um changeset (permite referenciar
        /// o resultado desta operação em uma posterior do mesmo changeset via "$N" no corpo JSON,
        /// por exemplo {"DocEntry": "$1"}). Se não informado, SLBatchRequestBuilder numera
        /// automaticamente (1, 2, 3...) por changeset, na ordem de inclusão.
        /// </summary>
        public int? ContentId { get; set; }

        /// <summary>
        /// Tipo .NET esperado no corpo de retorno desta operação — metadado para quem for interpretar
        /// a resposta do batch (SLBatchRequestBuilder só gera o texto da requisição; a leitura/parse
        /// da resposta multipart fica a cargo do chamador).
        /// </summary>
        public Type? ResponseType { get; set; }

        public SLBatchOperation(HttpMethod method, SLODataQuery query)
        {
            Method = method;
            Path = query.Build();
        }

        public SLBatchOperation WithHeader(string name, string value)
        {
            Headers[name] = value;
            return this;
        }

        public SLBatchOperation WithBody(object body)
        {
            Body = body;
            return this;
        }

        public SLBatchOperation WithContentId(int contentId)
        {
            ContentId = contentId;
            return this;
        }

        /// <summary>Define o tipo .NET esperado no retorno desta operação.</summary>
        public SLBatchOperation ReturningAs<T>()
        {
            ResponseType = typeof(T);
            return this;
        }

        /// <summary>
        /// Adiciona "Prefer: return-no-content" — a Service Layer confirma a operação sem devolver o
        /// objeto criado/atualizado no corpo da resposta.
        /// </summary>
        public SLBatchOperation WithReturnNoContent() => WithHeader("Prefer", "return-no-content");
    }
}
