using SapB1SL.Domain.SLs.Queries;

namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Um batch request completo da Service Layer: uma sequência ordenada de operações avulsas
    /// (tipicamente GET) e/ou changesets (grupos atômicos de POST/PATCH/PUT/DELETE). Monte a
    /// instância e passe para ISLBatchRequestBuilder.Build(...) para gerar o texto multipart/mixed.
    /// </summary>
    public class SLBatchRequest
    {
        private readonly List<ISLBatchRequestPart> _parts = new();

        /// <summary>Partes na ordem em que devem aparecer no batch (mesma ordem em que a Service Layer devolve as respostas).</summary>
        public IReadOnlyList<ISLBatchRequestPart> Parts => _parts;

        /// <summary>Todas as operações do batch, achatando os changesets, na ordem de envio.</summary>
        public IEnumerable<SLBatchOperation> AllOperations
        {
            get
            {
                foreach (var part in _parts)
                {
                    if (part is SLBatchOperation operation) yield return operation;
                    else if (part is SLBatchChangeset changeset)
                        foreach (var changesetOperation in changeset.Operations) yield return changesetOperation;
                }
            }
        }

        /// <summary>Adiciona uma operação avulsa, fora de qualquer changeset (não-transacional; use para GET).</summary>
        public SLBatchOperation Add(HttpMethod method, SLODataQuery query)
        {
            var operation = new SLBatchOperation(method, query);
            _parts.Add(operation);
            return operation;
        }

        public SLBatchOperation AddGet(SLODataQuery query) => Add(HttpMethod.Get, query);
        public SLBatchOperation AddPost(SLODataQuery query) => Add(HttpMethod.Post, query);
        public SLBatchOperation AddPatch(SLODataQuery query) => Add(HttpMethod.Patch, query);
        public SLBatchOperation AddPut(SLODataQuery query) => Add(HttpMethod.Put, query);
        public SLBatchOperation AddDelete(SLODataQuery query) => Add(HttpMethod.Delete, query);

        /// <summary>Inicia um novo changeset — as operações adicionadas a ele são tratadas como uma única transação.</summary>
        public SLBatchChangeset AddChangeset()
        {
            var changeset = new SLBatchChangeset();
            _parts.Add(changeset);
            return changeset;
        }
    }
}
