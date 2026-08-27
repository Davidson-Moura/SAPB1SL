namespace SapB1SL.Domain.SLs.Models
{
    public class SAPB1SLFilterBase
    {
        public int Page { get; set; } = 1;
        public int Take { get; set; } = 10;
        public int Skip
        {
            get => (Page - 1) * Take;
        }
        public void Verify()
        {
            if (Page <= 0) Page = 1;
            if (Take <= 0) Take = 10;
        }
        public string? Search { get; set; }
    }
}
