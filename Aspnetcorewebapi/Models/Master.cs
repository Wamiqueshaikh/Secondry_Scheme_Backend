using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Master
    {
        public string SrNo { get; set; } = null!;
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? InvoiceNo { get; set; }
        public string? SupplierGroup { get; set; }
        public string? Supplier { get; set; }
        public string? PoNo { get; set; }
        public string? Location { get; set; }
        public string? Payment { get; set; }
        public string? ForeignCurrency { get; set; }
        public decimal? ForeignAmount { get; set; }
        public decimal? ExchangeRate { get; set; }
    }
}
