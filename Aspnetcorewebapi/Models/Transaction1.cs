using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Transaction1
    {
        public int SN { get; set; }
        public int? TranId { get; set; }
        public DateTime? ValueDate { get; set; }
        public DateTime? TransactionDate { get; set; }
        public DateTime? TransactionPostedDate { get; set; }
        public string? ChequeNoRefNo { get; set; }
        public string? TransactionRemarks { get; set; }
        public decimal? WithdrawalAmtInr { get; set; }
        public decimal? DepositAmtInr { get; set; }
        public decimal? BalanceInr { get; set; }
    }
}
