using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class DailyTimecard
    {
        public string UserName { get; set; } = null!;
        public DateTime Date { get; set; }
        public string ProjectCode { get; set; } = null!;
        public decimal Hours { get; set; }
        public decimal Cost { get; set; }
        public decimal BillableAmount { get; set; }
        public int Dtid { get; set; }
    }
}
