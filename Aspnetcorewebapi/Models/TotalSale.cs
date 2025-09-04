using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TotalSale
    {
        public string? SummaryId { get; set; }
        public string? TransactionType { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Point { get; set; }
        public string? Unit { get; set; }
        public string? Type { get; set; }
        public string RegionName { get; set; } = null!;
        public string Branch { get; set; } = null!;
        public string Customer { get; set; } = null!;
        public string Category { get; set; } = null!;
        public string SubCategory { get; set; } = null!;
        public string Finish { get; set; } = null!;
        public string MaterialCode { get; set; } = null!;
        public int? SecSaleInvId { get; set; }
        public double? BasicRate { get; set; }
        public double? Amount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? AmountAfterDiscount { get; set; }
        public double? SaleQty { get; set; }
    }
}
