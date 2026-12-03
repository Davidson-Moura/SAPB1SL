namespace SapB1SL.Domain.SLs.Entities.Enums
{
    public enum SLDocumentAuthorizationStatusEnum
    {
        dasWithout = 0,
        dasPending = 1,
        dasApproved = 2,
        dasRejected = 3,
        dasGenerated = 4,
        dasGeneratedbyAuthorizer = 5,
        dasCancelled = 6
    }
}