namespace SapB1SL.Domain.SLs.Batches
{
    /// <summary>
    /// Motor que gera o texto multipart/mixed de um batch request da Service Layer a partir de um
    /// SLBatchRequest. Para enviar o resultado, faça um POST para "$batch" com o corpo em
    /// SLBatchRequestContent.Body e o cabeçalho
    /// "Content-Type: multipart/mixed;boundary={SLBatchRequestContent.Boundary}".
    /// </summary>
    public interface ISLBatchRequestBuilder
    {
        SLBatchRequestContent Build(SLBatchRequest request);
    }
    /*
    //var request = new SLBatchRequest();
    //var changeset = request.AddChangeset();
    //changeset.AddPost(SLODataQuery.For("JournalEntries")).WithBody(journalEntry).WithHeader("B1S-ReplaceCollectionsOnPatch", "true");
    //changeset.AddPost(SLODataQuery.For("PurchaseInvoices"))
    //    .WithBody(purchaseInvoice)
    //    .WithHeader("B1S-ReplaceCollectionsOnPatch", "true")
    //    .WithReturnNoContent();
    //var content = builder.Build(request);
     */
}
