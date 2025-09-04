using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Transaction
    {
        public int Aid { get; set; }
        public string? Account { get; set; }
        public DateTime? Date { get; set; }
        public string? Transaction1 { get; set; }
        public string? TransactionPartner { get; set; }
        public string? TransactionResource { get; set; }
        public decimal? AmountInInr { get; set; }
        public decimal? AmountInOriginalCurrency { get; set; }
        public decimal? OriginalCurrency { get; set; }
    }
}
