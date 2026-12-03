namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Marca um item de SLBatchResponse.Parts: uma SLBatchOperationResponse avulsa (fora de
    /// qualquer changeset) ou uma SLBatchChangesetResponse (grupo de respostas de um mesmo
    /// changeset) — mesma estrutura de ISLBatchRequestPart, do lado da resposta.
    /// </summary>
    public interface ISLBatchResponsePart
    {
    }
}
