using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.WithholdingTaxCodes
{
    /// <summary>
    /// SAP EntityType "WithholdingTaxCode" (recurso "WithholdingTaxCodes" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: WithholdingTaxCodes_Line.
    /// </summary>
    public class WithholdingTaxCodeSL
    {
        public string? WTCode { get; set; }
        public string? WTName { get; set; }

        /// <summary>SAP WithholdingTaxCodeCategoryEnum.</summary>
        public string? Category { get; set; }

        /// <summary>SAP WithholdingTaxCodeBaseTypeEnum.</summary>
        public string? BaseType { get; set; }
        public double? BaseAmount { get; set; }
        public string? OfficialCode { get; set; }
        public string? Account { get; set; }

        /// <summary>SAP WithholdingTypeEnum.</summary>
        public string? WithholdingType { get; set; }

        /// <summary>SAP RoundingTypeEnum.</summary>
        public string? RoundingType { get; set; }
        public int? Section { get; set; }
        public double? Threshold { get; set; }
        public double? Surcharge { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Concessional { get; set; }
        public int? Assessee { get; set; }
        public string? APTDSAccount { get; set; }
        public string? APSurchargeAccount { get; set; }
        public string? APCessAccount { get; set; }
        public string? APHSCAccount { get; set; }
        public string? APIGSTAccount { get; set; }
        public string? APCGSTAccount { get; set; }
        public string? APSGSTAccount { get; set; }
        public string? APUTGSTAccount { get; set; }
        public string? APCessGSTAccount { get; set; }
        public string? ARTDSAccount { get; set; }
        public string? ARSurchargeAccount { get; set; }
        public string? ARCessAccount { get; set; }
        public string? ARHSCAccount { get; set; }
        public string? ARIGSTAccount { get; set; }
        public string? ARCGSTAccount { get; set; }
        public string? ARSGSTAccount { get; set; }
        public string? ARUTGSTAccount { get; set; }
        public string? ARCessGSTAccount { get; set; }
        public string? ARTCSInterimAccount { get; set; }
        public string? ARSurchargeInterimAccount { get; set; }
        public string? ARCessInterimAccount { get; set; }
        public string? ARHSCInterimAccount { get; set; }
        public string? APTCSInterimAccount { get; set; }
        public string? APSurchargeInterimAccount { get; set; }
        public string? APCessInterimAccount { get; set; }
        public string? APHSCInterimAccount { get; set; }
        public int? Location { get; set; }

        /// <summary>SAP ReturnTypeEnum.</summary>
        public string? ReturnType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Inactive { get; set; }
        public int? CSTCodeIncomingID { get; set; }
        public int? CSTCodeOutgoingID { get; set; }
        public string? NatureOfCalculationBaseCode { get; set; }
        public int? TypeID { get; set; }
        public double? Rate { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public double? MinimumTaxableAmount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? IsProgressiveTax { get; set; }
        public string? Currency { get; set; }

        /// <summary>SAP TdsTypeEnum.</summary>
        public string? TdsType { get; set; }
        public double? TransactonThreshold { get; set; }
        public int? EBooksWTaxCategory { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NonDeductThreshold { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? UseInAPDPR { get; set; }
    }
    public class WithholdingTaxCodeSLFilter : SAPB1SLFilterBase
    {

    }
}
