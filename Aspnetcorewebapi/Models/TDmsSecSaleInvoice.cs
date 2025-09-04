using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TDmsSecSaleInvoice
    {
        public int SecSaleInvId { get; set; }
        public string? Region { get; set; }
        public string? BranchOfficeName { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string DistributorCode { get; set; } = null!;
        public string? DistributorCodeSap { get; set; }
        public string? DistributorName { get; set; }
        public string? DistributorGst { get; set; }
        public string? HqTown { get; set; }
        public string? GroupBaCode { get; set; }
        public string? GroupBaName { get; set; }
        public string? BaCode { get; set; }
        public string? BaName { get; set; }
        public string? BaGstin { get; set; }
        public string ItemCode { get; set; } = null!;
        public string? ItemCodeSap { get; set; }
        public string? ItemDescription { get; set; }
        public string? ItemGroup { get; set; }
        public string? ItemUnit { get; set; }
        public string? ProductDivision { get; set; }
        public string? Family { get; set; }
        public string? ItemCatg { get; set; }
        public string? Emission { get; set; }
        public string? FireGradeType { get; set; }
        public string? FscType { get; set; }
        public string? BrdGrade { get; set; }
        public string? Thickness { get; set; }
        public string? Size { get; set; }
        public string? Finish { get; set; }
        public string? Design { get; set; }
        public string? BrandMisGroup { get; set; }
        public string? BrandGroup { get; set; }
        public string? BrandSubGroup { get; set; }
        public double SaleQty { get; set; }
        public double? FocQty { get; set; }
        public double? BasicRate { get; set; }
        public double? Amount { get; set; }
        public double? DiscountAmount { get; set; }
        public double? AmountAfterDiscount { get; set; }
        public string? TransactionType { get; set; }
        public string? Month { get; set; }
        public string? Year { get; set; }
        public string? Bm { get; set; }
        public string? EcodeBm { get; set; }
        public string? Rsm { get; set; }
        public string? EcodeRsm { get; set; }
        public string? Frontliner { get; set; }
        public string? FrontlinerCode { get; set; }
        public string? DesignationOfFrontliner { get; set; }
        public string? AsmName { get; set; }
        public string? EcodeAsm { get; set; }
        public string? DesignationOfAsm { get; set; }
        public string? PinCode { get; set; }
        public string? Town { get; set; }
        public string? Cluster { get; set; }
        public string? State { get; set; }
        public string? BaRegion { get; set; }
        public string? BaTypeCatg { get; set; }
        public string? TownClassification { get; set; }
        public string? SaleType { get; set; }
        public string? InvoiceCreatedOn { get; set; }
        public string? InvoiceModifiedOn { get; set; }
        public string? BaAddress { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string IndexKey { get; set; } = null!;
        public int? Check { get; set; }
        public string? SalesBaType { get; set; }
    }
}
