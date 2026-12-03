using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.AdditionalExpenses
{
    /// <summary>
    /// SAP EntityType "AdditionalExpense" (recurso "AdditionalExpenses" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class AdditionalExpenseSL
    {
        public string? Name { get; set; }
        public string? RevenuesAccount { get; set; }
        public string? ExpenseAccount { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? TaxLiable { get; set; }
        public double? FixedAmountRevenues { get; set; }
        public double? FixedAmountExpenses { get; set; }
        public string? OutputVATGroup { get; set; }
        public string? InputVATGroup { get; set; }

        /// <summary>SAP BoAeDistMthd.</summary>
        public string? DistributionMethod { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Includein1099 { get; set; }
        public string? FreightOffsetAccount { get; set; }
        public string? WTLiable { get; set; }
        public int? ExpensCode { get; set; }
        public string? ExpenseExemptedAccount { get; set; }
        public string? RevenuesExemptedAccount { get; set; }
        public string? DistributionRule { get; set; }

        /// <summary>SAP DrawingMethodEnum.</summary>
        public string? DrawingMethod { get; set; }

        /// <summary>SAP FreightTypeEnum.</summary>
        public string? FreightType { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Stock { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? LastPurchasePrice { get; set; }
        public string? Project { get; set; }
        public string? DistributionRule2 { get; set; }
        public string? DistributionRule3 { get; set; }
        public string? DistributionRule4 { get; set; }
        public string? DistributionRule5 { get; set; }
        public int? DataVersion { get; set; }

        /// <summary>SAP SAFTProductTypeEnum.</summary>
        public string? SAFTProductType { get; set; }
        public string? SAFTProductTypeEx { get; set; }
    }

    public class AdditionalExpenseSLFilter : SAPB1SLFilterBase
    {

    }
}
