using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Budgets
{
    /// <summary>
    /// SAP EntityType "Budget" (recurso "Budgets" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: BudgetLine, BudgetCostAccountingLine.
    /// </summary>
    public class BudgetSL
    {
        public double? FutureAnnualExpensesCreditSys { get; set; }
        public double? FutureAnnualExpensesCreditLoc { get; set; }
        public double? FutureAnnualExpensesDebitSys { get; set; }
        public double? FutureAnnualExpensesDebitLoc { get; set; }
        public double? FutureAnnualRevenuesCredit { get; set; }
        public double? FutureAnnualRevenuesDebit { get; set; }
        public double? FutureRevenuesDebitSys { get; set; }
        public double? FutureRevenuesDebitLoc { get; set; }
        public double? ParentAccPercent { get; set; }
        public DateTime? StartofFiscalYear { get; set; }
        public string? ParentAccountKey { get; set; }
        public double? TotalAnnualBudgetDebitSys { get; set; }
        public double? BudgetBalanceDebitSys { get; set; }
        public double? BudgetBalanceDebitLoc { get; set; }
        public double? TotalAnnualBudgetDebitLoc { get; set; }
        public double? TotalAnnualBudgetCreditSys { get; set; }
        public double? TotalAnnualBudgetCreditLoc { get; set; }
        public double? BudgetBalanceCreditSys { get; set; }
        public double? BudgetBalanceCreditLoc { get; set; }
        public int? DivisionCode { get; set; }
        public string? AccountCode { get; set; }
        public int? Numerator { get; set; }
        public int? BudgetScenario { get; set; }
    }

    public class BudgetSLFilter : SAPB1SLFilterBase
    {
    }
}
