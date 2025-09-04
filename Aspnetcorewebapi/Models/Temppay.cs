using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Temppay
    {
        public string? Region { get; set; }
        public string? BranchOfficeName { get; set; }
        public string? BranchCode { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string Unit { get; set; } = null!;
        public decimal Point { get; set; }
        public string? Type { get; set; }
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
        public string DistributorCode { get; set; } = null!;
        public string? DistributorName { get; set; }
        public string? DistributorCodeSap { get; set; }
        public string? DistributorGst { get; set; }
        public string? BaCode { get; set; }
        public string? BaName { get; set; }
        public string? BaGstin { get; set; }
        public string? InvoiceCreatedDate { get; set; }
        public string? CreatedDate { get; set; }
        public double? TotSaleQty { get; set; }
        public double? SaleQty { get; set; }
        public decimal? SalesAmount { get; set; }
        public double? ReturnsQty { get; set; }
        public double? ReturnAmount { get; set; }
        public double? FocQty { get; set; }
        public decimal? Amount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? AmountAfterDiscount { get; set; }
        public double? TargetAchieved { get; set; }
        public string? SlabAchieved { get; set; }
        public double? AmountForPayout { get; set; }
    }
}
