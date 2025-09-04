using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class CategoryMaster
    {
        public int Id { get; set; }
        public int? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
    }
}
