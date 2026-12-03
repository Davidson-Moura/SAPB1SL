namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>Respostas de todas as operações de um mesmo changeset, na ordem em que foram enviadas.</summary>
    public class SLBatchChangesetResponse : ISLBatchResponsePart
    {
        public IReadOnlyList<SLBatchOperationResponse> Operations { get; }

        public SLBatchChangesetResponse(IReadOnlyList<SLBatchOperationResponse> operations)
        {
            Operations = operations;
        }
    }
}
