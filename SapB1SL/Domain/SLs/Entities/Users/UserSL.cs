using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.Users
{
    /// <summary>
    /// SAP EntityType "User" (recurso "Users" da Service
    /// Layer). Fidelidade total às propriedades escalares reais, exceto UDFs ("U_*"). Não modeladas
    /// ainda: UserPermissionItem, UserActionRecordItem, UserGroupByUserItem, UserBranchAssignmentItem.
    /// </summary>
    public class UserSL
    {
        public int? InternalKey { get; set; }
        public string? UserPassword { get; set; }
        public string? UserCode { get; set; }
        public string? UserName { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Superuser { get; set; }
        public string? eMail { get; set; }
        public string? MobilePhoneNumber { get; set; }
        public string? Defaults { get; set; }
        public string? FaxNumber { get; set; }
        public int? Branch { get; set; }
        public int? Department { get; set; }

        /// <summary>SAP BoSuppLangs.</summary>
        public string? LanguageCode { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Locked { get; set; }

        /// <summary>SAP BoUserGroup.</summary>
        public string? Group { get; set; }
        public double? MaxDiscountGeneral { get; set; }
        public double? MaxDiscountSales { get; set; }
        public double? MaxDiscountPurchase { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CashLimit { get; set; }
        public double? MaxCashAmtForIncmngPayts { get; set; }
        public DateTime? LastLogoutDate { get; set; }
        public TimeSpan? LastLoginTime { get; set; }
        public TimeSpan? LastLogoutTime { get; set; }
        public TimeSpan? LastPasswordChangeTime { get; set; }
        public string? LastPasswordChangedBy { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? NaturalPer { get; set; }
    }

    public class UserSLFilter : SAPB1SLFilterBase
    {

    }
}
