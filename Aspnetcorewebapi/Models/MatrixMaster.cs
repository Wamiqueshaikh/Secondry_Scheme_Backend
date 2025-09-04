using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class MatrixMaster
    {
        public int Id { get; set; }
        public string? MatrixName { get; set; }
        public string? MatrixId { get; set; }
        public string? Level1Approver { get; set; }
        public string? Level2Approver { get; set; }
        public string? Level3Approver { get; set; }
        public string? Level4Approver { get; set; }
        public string? Level5Approver { get; set; }
        public string? Level6Approver { get; set; }
        public string? Level7Approver { get; set; }
        public string? Level8Approver { get; set; }
        public string? Level9Approver { get; set; }
        public string? Level10Approver { get; set; }
    }
}
