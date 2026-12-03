using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesTaxCodes
{
    /// <summary>
    /// SAP EntityType "SalesTaxCode" (recurso "SalesTaxCodes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: SalesTaxCodes_Line.
    /// </summary>
    public class SalesTaxCodeSL
    {
        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ValidForAR { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? ValidForAP { get; set; }
        public int? UserSignature { get; set; }
        public double? Rate { get; set; }
        public string? Name { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Freight { get; set; }
        public string? Code { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsItemLevel { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactive { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? FADebit { get; set; }
        public int? TypeFormulaCombId { get; set; }
        public string? CFOPIn { get; set; }
        public string? CFOPOut { get; set; }
    }

    public class SalesTaxCodeSLFilter : SAPB1SLFilterBase
    {
    }
}
