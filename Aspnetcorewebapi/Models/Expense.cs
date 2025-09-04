using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Expense
    {
        public int Id { get; set; }
        public string? Text { get; set; }
        public string? TransactionCode { get; set; }
        public string? WbsCode { get; set; }
        public string? Resource { get; set; }
        public string? ServRenderedMonth { get; set; }
        public string? ServRenderedYear { get; set; }
        public DateTime? ServRenderedDateFrom { get; set; }
        public DateTime? ServRenderedDateTo { get; set; }
        public decimal? Quantity { get; set; }
        public string? Billable { get; set; }
        public string? NonBillable { get; set; }
        public decimal? Billed { get; set; }
        public decimal? PaymentReceived { get; set; }
        public decimal? PaymentDone { get; set; }
        public string? Type { get; set; }
        public string? EnteredBy { get; set; }
        public DateTime? EnteredDate { get; set; }
        public TimeSpan? EnteredTime { get; set; }
        public string? Approved { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public TimeSpan? ApprovedTime { get; set; }
        public string? ProjectCode { get; set; }
        public string? Client { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal? TotalBillableAmount { get; set; }
        public string? StringId { get; set; }
        public string? Vendor { get; set; }
        public string? Bank { get; set; }
        public string? StplYesNo { get; set; }
        public string? CaYesNo { get; set; }
        public DateTime? ClientAddedOn { get; set; }
        public string? EnteredBy1 { get; set; }
        public string? AssetCode { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string? Items { get; set; }
        public decimal? BaseAmount { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateTime? EnteredDateTime { get; set; }
    }
}
