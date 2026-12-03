using System.Net.Http;
using SapB1SL.Domain.SLs.Queries;

namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Grupo de operações tratadas pela Service Layer como uma única transação: se qualquer operação
    /// falhar, todas as anteriores do mesmo changeset são revertidas. GET não é permitido dentro de
    /// um changeset pela especificação OData — para leituras, adicione a operação diretamente em
    /// SLBatchRequest (fora de um changeset).
    /// </summary>
    public class SLBatchChangeset : ISLBatchRequestPart
    {
        public List<SLBatchOperation> Operations { get; } = new();

        public SLBatchOperation Add(HttpMethod method, SLODataQuery query)
        {
            var operation = new SLBatchOperation(method, query);
            Operations.Add(operation);
            return operation;
        }

        public SLBatchOperation AddPost(SLODataQuery query) => Add(HttpMethod.Post, query);
        public SLBatchOperation AddPatch(SLODataQuery query) => Add(HttpMethod.Patch, query);
        public SLBatchOperation AddPut(SLODataQuery query) => Add(HttpMethod.Put, query);
        public SLBatchOperation AddDelete(SLODataQuery query) => Add(HttpMethod.Delete, query);
    }
}
