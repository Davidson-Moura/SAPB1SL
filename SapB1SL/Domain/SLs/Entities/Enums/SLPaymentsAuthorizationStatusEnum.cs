namespace SapB1SL.Domain.SLs.Entities.Enums
{
    public enum SLPaymentsAuthorizationStatusEnum
    {
        pasWithout = 0,
        pasPending = 1,
        pasApproved = 2,
        pasRejected = 3,
        pasGenerated = 4,
        pasGeneratedbyAuthorizer = 5,
        pasCancelled = 6
    }
    public struct SLPaymentsAuthorizationStatusMinEnum
    {
        public const string dasWithout = "-";
        public const string dasPending = "W";
        public const string dasApproved = "Y";
        public const string dasRejected = "N";
        public const string dasGenerated = "P";
        public const string dasGeneratedbyAuthorizer = "A";
        public const string dasCancelled = "C";
    }
}
