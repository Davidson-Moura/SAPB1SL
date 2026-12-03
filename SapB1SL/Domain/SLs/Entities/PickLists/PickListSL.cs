using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.PickLists
{
    /// <summary>
    /// SAP EntityType "PickList" (recurso "PickLists" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: PickListsLine.
    /// </summary>
    public class PickListSL
    {
        public int? Absoluteentry { get; set; }
        public string? Name { get; set; }
        public int? OwnerCode { get; set; }
        public string? OwnerName { get; set; }
        public DateTime? PickDate { get; set; }
        public string? Remarks { get; set; }

        /// <summary>SAP BoPickStatus.</summary>
        public string? Status { get; set; }

        public string? ObjectType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseBaseUnits { get; set; }

        public string? CreateQRCodeFrom { get; set; }
    }

    public class PickListSLFilter : SAPB1SLFilterBase
    {
    }
}
