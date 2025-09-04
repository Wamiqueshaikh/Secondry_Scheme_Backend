using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class QuotationSheet
    {
        public int? SecSaleInvId { get; set; }
        public string? Region { get; set; }
        public string? BranchOfficeName { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime? VoucherDate { get; set; }
        public int? DistributorCodeSap { get; set; }
        public string? DistributorName { get; set; }
        public string? DistributorGst { get; set; }
        public string? BaCode { get; set; }
        public string? BaName { get; set; }
        public string? BaGstin { get; set; }
        public string? ItemCodeSap { get; set; }
        public string? ItemDescription { get; set; }
        public string? ItemGroup { get; set; }
        public string? BrandMisGroup { get; set; }
        public string? BrandGroup { get; set; }
        public string? BrandSubGroup { get; set; }
        public int? SaleQtyDiscounted { get; set; }
        public string? AmountAfterDiscount { get; set; }
        public int Id { get; set; }
    }
}
