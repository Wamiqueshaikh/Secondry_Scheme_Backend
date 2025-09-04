using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TSalesPayoutCalculation
    {
        public long SalesPayoutCalculationId { get; set; }
        public string? SchSummaryId { get; set; }
        public string? Region { get; set; }
        public string? BranchCode { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string? Unit { get; set; }
        public decimal? Point { get; set; }
        public string? Type { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? Finish { get; set; }
        public string? MaterialCode { get; set; }
        public string? DistributorCode { get; set; }
        public string? DistributorName { get; set; }
        public string? DistributorCodeSap { get; set; }
        public string? DistributorGst { get; set; }
        public string? BaCode { get; set; }
        public string? BaName { get; set; }
        public string? BaGstin { get; set; }
        public string TargetAchievedAfterStateCheck { get; set; } = null!;
        public int? Slab1Value1 { get; set; }
        public int? Slab1Value2 { get; set; }
        public int? Slab2Value1 { get; set; }
        public int? Slab2Value2 { get; set; }
        public int? Slab3Value1 { get; set; }
        public int? Slab3Value2 { get; set; }
        public int? Slab4Value1 { get; set; }
        public int? Slab4Value2 { get; set; }
        public int? Slab5Value1 { get; set; }
        public int? Slab5Value2 { get; set; }
        public int? Slab6Value1 { get; set; }
        public int? Slab6Value2 { get; set; }
        public int? Slab7Value1 { get; set; }
        public int? Slab7Value2 { get; set; }
        public int? Slab8Value1 { get; set; }
        public int? Slab8Value2 { get; set; }
        public int? Slab9Value1 { get; set; }
        public int? Slab9Value2 { get; set; }
        public int? Slab10Value1 { get; set; }
        public int? Slab10Value2 { get; set; }
        public int? Slab11Value1 { get; set; }
        public int? Slab11Value2 { get; set; }
        public int? Slab12Value1 { get; set; }
        public int? Slab12Value2 { get; set; }
        public int? Slab13Value1 { get; set; }
        public int? Slab13Value2 { get; set; }
        public int? Slab14Value1 { get; set; }
        public int? Slab14Value2 { get; set; }
        public int? Slab15Value1 { get; set; }
        public int? Slab15Value2 { get; set; }
        public string? TotSaleQty { get; set; }
        public string? SaleQty { get; set; }
        public string? SalesAmount { get; set; }
        public string? ReturnsQty { get; set; }
        public string? ReturnAmount { get; set; }
        public string? FocQty { get; set; }
        public string? Amount { get; set; }
        public string? DiscountAmount { get; set; }
        public string? AmountAfterDiscount { get; set; }
        public string? TargetAchieved { get; set; }
        public string? SlabAchieved { get; set; }
        public string? AmountForPayout { get; set; }
        public bool? GeneratePayout { get; set; }
        public string? PayOutCalculationId { get; set; }
        public DateTime? CreatedOn { get; set; }
        public bool? CreateRequest { get; set; }
        public string? DistributorException { get; set; }
    }
}
