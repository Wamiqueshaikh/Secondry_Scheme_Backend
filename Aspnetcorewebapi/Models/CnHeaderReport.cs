using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class CnHeaderReport
    {
        public string? CnRequestId { get; set; }
        public DateTime? CnCreatedOn { get; set; }
        public string CnCreatedBy { get; set; } = null!;
        public string? DistributorCode { get; set; }
        public string DistributorName { get; set; } = null!;
        public string? DistributorSalesOffice { get; set; }
        public string BranchName { get; set; } = null!;
        public string Region { get; set; } = null!;
        public string? DealerCode { get; set; }
        public string? DealerName { get; set; }
        public string? CreditMemo { get; set; }
        public string? Invoice { get; set; }
        public DateTime? PayoutCreatedOn { get; set; }
        public string PayoutCreatedBy { get; set; } = null!;
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string? PayoutId { get; set; }
        public string? ErrorType { get; set; }
        public string? ErrorMessage { get; set; }
        public decimal? CnAmount { get; set; }
    }
}
