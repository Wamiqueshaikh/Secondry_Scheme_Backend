using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class MassTransaction
    {
        public int Sno { get; set; }
        public string? Id { get; set; }
        public string? Gstin { get; set; }
        public string? Activity { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Createdon { get; set; }
        public string? Status1 { get; set; }
        public string? Status2 { get; set; }
        public string? Indicator { get; set; }
        public string? Requestid { get; set; }
        public string? Status3 { get; set; }
    }
}
