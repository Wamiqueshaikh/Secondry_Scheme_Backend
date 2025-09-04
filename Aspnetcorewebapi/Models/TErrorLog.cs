using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TErrorLog
    {
        public long ErrorId { get; set; }
        public string? ErrorMesage { get; set; }
        public string? StackException { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }
}
