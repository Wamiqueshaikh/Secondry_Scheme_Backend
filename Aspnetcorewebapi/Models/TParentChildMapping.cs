using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Aspnetcorewebapi.Models
{
    public partial class TParentChildMapping
    {
        [Key]
        public int ParentChildId { get; set; }
        public string? DealerName { get; set; }
        public string? GSTNo { get; set; } = null!;
        public string? Type { get; set; }
        public string? ParentId { get; set; }
    }
}
