using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.SalesPersons
{
    /// <summary>
    /// SAP EntityType "SalesPerson" (recurso "SalesPersons" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: nenhuma.
    /// </summary>
    public class SalesPersonSL
    {
        public int? SalesEmployeeCode { get; set; }
        public string? SalesEmployeeName { get; set; }
        public string? Remarks { get; set; }
        public double? CommissionForSalesEmployee { get; set; }
        public int? CommissionGroup { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Locked { get; set; }
        public int? EmployeeID { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Active { get; set; }
        public string? Telephone { get; set; }
        public string? Mobile { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
    }
    public class SalesPersonSLFilter : SAPB1SLFilterBase
    {

    }
}
