using SapB1SL.Domain.SLs.Models;

namespace SapB1SL.Domain.SLs.Entities.StockTransfers
{
    /// <summary>
    /// SAP EntityType "StockTransfer" (recursos "InventoryTransferRequests", "StockTransferDrafts",
    /// "StockTransfers" da Service Layer). Fidelidade total às propriedades escalares reais, exceto
    /// UDFs ("U_*"). Não modeladas ainda: StockTransfer_ApprovalRequest, ElectronicProtocol,
    /// StockTransferLine, StockTransferTaxExtension, DocumentReference, EDeliveryInfo.
    /// </summary>
    public class StockTransferSL
    {
        public int? DocEntry { get; set; }
        public int? Series { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? Printed { get; set; }
        public DateTime? DocDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? CardCode { get; set; }
        public string? CardName { get; set; }
        public string? Address { get; set; }
        public string? Reference1 { get; set; }
        public string? Reference2 { get; set; }
        public string? Comments { get; set; }
        public string? JournalMemo { get; set; }
        public int? PriceList { get; set; }
        public int? SalesPersonCode { get; set; }
        public string? FromWarehouse { get; set; }
        public string? ToWarehouse { get; set; }
        public DateTime? CreationDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? FinancialPeriod { get; set; }
        public int? TransNum { get; set; }
        public int? DocNum { get; set; }
        public DateTime? TaxDate { get; set; }
        public int? ContactPerson { get; set; }
        public string? FolioPrefixString { get; set; }
        public int? FolioNumber { get; set; }
        public string? DocObjectCode { get; set; }

        /// <summary>SAP StockTransferAuthorizationStatusEnum.</summary>
        public string? AuthorizationStatus { get; set; }
        public int? BPLID { get; set; }
        public string? BPLName { get; set; }
        public string? VATRegNum { get; set; }
        public string? AuthorizationCode { get; set; }
        public DateTime? StartDeliveryDate { get; set; }
        public TimeSpan? StartDeliveryTime { get; set; }
        public DateTime? EndDeliveryDate { get; set; }
        public TimeSpan? EndDeliveryTime { get; set; }
        public string? VehiclePlate { get; set; }
        public string? ATDocumentType { get; set; }
        public int? EDocExportFormat { get; set; }

        /// <summary>SAP ElecCommStatusEnum.</summary>
        public string? ElecCommStatus { get; set; }
        public string? ElecCommMessage { get; set; }
        public string? PointOfIssueCode { get; set; }

        /// <summary>SAP FolioLetterEnum.</summary>
        public string? Letter { get; set; }
        public int? FolioNumberFrom { get; set; }
        public int? FolioNumberTo { get; set; }
        public int? AttachmentEntry { get; set; }

        /// <summary>SAP BoStatus.</summary>
        public string? DocumentStatus { get; set; }
        public string? ShipToCode { get; set; }
        public string? SAPPassport { get; set; }
        public int? LastPageFolioNumber { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? DutyStatus { get; set; }
        public string? CreateQRCodeFrom { get; set; }

        /// <summary>SLYesNo.Yes/No.</summary>
        public string? CopyDutyStatus { get; set; }
    }

    public class StockTransferSLFilter : SAPB1SLFilterBase
    {
    }
}
