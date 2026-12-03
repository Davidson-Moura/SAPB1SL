namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Marca um item que pode compor um SLBatchRequest, na ordem em que deve aparecer no corpo
    /// multipart final: uma SLBatchOperation avulsa (ex.: GET, renderizada direto sob o boundary
    /// do batch, fora de qualquer changeset) ou um SLBatchChangeset (grupo de operações tratadas
    /// como uma única transação pela Service Layer).
    /// </summary>
    public interface ISLBatchRequestPart
    {
    }
}
