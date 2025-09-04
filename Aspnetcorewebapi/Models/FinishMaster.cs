using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Finishmaster
    {
        public string? Category { get; set; }
        public string? Subcategory { get; set; }
        public string? Finish { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public DateTime? ArchivalDatetime { get; set; }
        public string? Status { get; set; }
        public string? Finishdesc { get; set; }
    }
}
