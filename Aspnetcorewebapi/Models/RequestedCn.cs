using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class RequestedCn
    {
        public string? CnRequestId { get; set; }
        public string? Payoutid { get; set; }
        public string? DistributorCodeSap { get; set; }
        public string? CreditMemo { get; set; }
        public string? Invoice { get; set; }
        public string? ErrorType { get; set; }
        public string? ErrorMessage { get; set; }
        public int Sno { get; set; }
        public DateTime? Createdon { get; set; }
        public string? Createdby { get; set; }
        public string? HeaderText { get; set; }
    }
}
