using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class ApprovalMaster
    {
        public string MatrixId { get; set; } = null!;
        public string? MatrixName { get; set; }
        public string? Type { get; set; }
        public string? Level1 { get; set; }
        public string? Level2 { get; set; }
        public string? Level3 { get; set; }
        public string? Level4 { get; set; }
        public string? Level5 { get; set; }
        public string? Level6 { get; set; }
        public string? Level7 { get; set; }
        public string? Level8 { get; set; }
        public string? Level9 { get; set; }
        public string? Level10 { get; set; }
        public string? Createdby { get; set; }
        public DateTime? Createdon { get; set; }
        public string? Changedby { get; set; }
        public DateTime? Changedon { get; set; }
        public int Sno { get; set; }
    }
}
