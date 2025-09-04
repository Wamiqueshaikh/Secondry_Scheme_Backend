using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class SalesDatum
    {
        public string? Region { get; set; }
        public string? BranchOfficeName { get; set; }
        public string? BranchCode { get; set; }
        public int SecSaleInvId { get; set; }
        public double SaleQty1 { get; set; }
        public double? FocQty { get; set; }
        public double? BasicRate { get; set; }
        public double? Amount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? AmountAfterDiscount { get; set; }
        public string DistributorCode { get; set; } = null!;
        public string? DistributorName { get; set; }
        public string? DistributorCodeSap { get; set; }
        public string? DistributorGst { get; set; }
        public string? BaCode { get; set; }
        public string? BaName { get; set; }
        public string? BaGstin { get; set; }
        public string? BaZone { get; set; }
        public string? BaBranch { get; set; }
        public string? InvoiceCreatedDate { get; set; }
        public string? CreatedDate { get; set; }
        public string? TransactionType { get; set; }
    }
}
