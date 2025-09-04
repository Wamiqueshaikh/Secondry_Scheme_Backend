using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class PointMaster
    {
        public int Id { get; set; }
        public int? Zone { get; set; }
        public int? Branch { get; set; }
        public int? Batype { get; set; }
        public int? Category { get; set; }
        public int? SubCategory { get; set; }
        public int? Finish { get; set; }
    }
}
