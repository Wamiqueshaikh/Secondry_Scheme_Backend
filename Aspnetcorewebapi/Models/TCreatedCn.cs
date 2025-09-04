using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TCreatedCn
    {
        public long CreatedCnid { get; set; }
        public string? PayoutId { get; set; }
        public string? CreditMemo { get; set; }
        public string? CreditMemoInvoice { get; set; }
        public string? ErrorType { get; set; }
        public string? ErrorMessage { get; set; }
        public string? RequestedId { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
