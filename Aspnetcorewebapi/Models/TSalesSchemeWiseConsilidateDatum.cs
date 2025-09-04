using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TSalesSchemeWiseConsilidateDatum
    {
        public long SchConsilidateDataId { get; set; }
        public string? SchConsilidateId { get; set; }
        public string? SchStartDate { get; set; }
        public string? SchEndDate { get; set; }
        public string? Region { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string BranchCode { get; set; } = null!;
        public string? Point { get; set; }
        public string? Unit { get; set; }
        public string? Type { get; set; }
        public string? Customer { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? Finish { get; set; }
        public string? MaterialCode { get; set; }
        public string? TotalSaleQty { get; set; }
        public string? ReturnsQty { get; set; }
        public string? NetQty { get; set; }
        public string? TotalSaleAmount { get; set; }
        public string? TotalReturnAmount { get; set; }
        public string? NetAmount { get; set; }
        public string? DiscountAmount { get; set; }
        public string? AmountAfterDiscount { get; set; }
        public string? ApprovalLevel { get; set; }
    }
}
