using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.AccountSegmentations
{
    /// <summary>
    /// SAP EntityType "AccountSegmentation" (recurso "AccountSegmentations" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: AccountSegmentationsCategory.
    /// </summary>
    public class AccountSegmentationSL
    {
        public int? Numerator { get; set; }
        public string? Name { get; set; }
        public int? Size { get; set; }

        /// <summary>SAP AccountSegmentationTypeEnum.</summary>
        public string? Type { get; set; }
    }
    public class AccountSegmentationSLFilter : SAPB1SLFilterBase
    {

    }
}
