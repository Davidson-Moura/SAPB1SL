using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Teams
{
    /// <summary>
    /// SAP EntityType "Team" (recurso "Teams" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: TeamMembers.
    /// </summary>
    public class TeamSL
    {
        public int? TeamID { get; set; }
        public string? TeamName { get; set; }
        public string? Description { get; set; }
    }

    public class TeamSLFilter : SAPB1SLFilterBase
    {
    }
}
