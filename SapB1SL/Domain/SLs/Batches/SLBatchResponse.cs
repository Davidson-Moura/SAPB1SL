using SapB1SL.Domain.Exceptions;

namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Resposta completa de um batch da Service Layer, já interpretada: uma sequência de partes na
    /// mesma ordem da requisição — operações avulsas ou changesets (com suas operações agrupadas).
    /// Produzida por ISLBatchResponseParser.
    /// </summary>
    public class SLBatchResponse
    {
        public IReadOnlyList<ISLBatchResponsePart> Parts { get; }

        public SLBatchResponse(IReadOnlyList<ISLBatchResponsePart> parts)
        {
            Parts = parts;
        }

        /// <summary>Todas as respostas de operação, achatando os changesets, na ordem da requisição.</summary>
        public IEnumerable<SLBatchOperationResponse> AllOperations
        {
            get
            {
                foreach (var part in Parts)
                {
                    if (part is SLBatchOperationResponse operation) yield return operation;
                    else if (part is SLBatchChangesetResponse changeset)
                        foreach (var changesetOperation in changeset.Operations) yield return changesetOperation;
                }
            }
        }

        public bool IsSuccess => AllOperations.All(operation => operation.IsSuccess);

        /// <summary>Busca a resposta de uma operação pelo Content-ID (avulsa ou dentro de qualquer changeset).</summary>
        public SLBatchOperationResponse? GetByContentId(int contentId) =>
            AllOperations.FirstOrDefault(operation => operation.ContentId == contentId);

        /// <summary>Lança SAP_B1_SLException resumindo as falhas, se houver alguma; não faz nada se todas as operações tiverem sucesso.</summary>
        public void EnsureSuccess()
        {
            var failures = AllOperations.Where(operation => !operation.IsSuccess).ToList();
            if (failures.Count == 0) return;

            var details = failures.Select(f =>
                $"Content-ID {(f.ContentId?.ToString() ?? "?")} ({f.StatusCode}): {f.ErrorMessage ?? f.RawBody}");
            throw new SAP_B1_SLException(SAP_B1_SLErrorEnum.BatchRequestOperationOneOrMoreErrors, string.Join(" | ", details));
        }
    }
}
