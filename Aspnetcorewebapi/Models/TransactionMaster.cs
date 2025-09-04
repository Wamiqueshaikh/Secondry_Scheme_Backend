using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TransactionMaster
    {
        public string Code { get; set; } = null!;
        public string? TransactionCode { get; set; }
        public string? ReportGroup { get; set; }
        public string? MandatoryField { get; set; }
    }
}
