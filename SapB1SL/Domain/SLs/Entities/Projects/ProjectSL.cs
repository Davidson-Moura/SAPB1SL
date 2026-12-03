using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Projects
{
    public class ProjectSL
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Active { get; set; }
    }

    public class ProjectSLFilter : SAPB1SLFilterBase
    {
    }
}
