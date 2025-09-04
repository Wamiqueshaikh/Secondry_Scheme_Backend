using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class SubCategoryMaster
    {
        public int Id { get; set; }
        public int? SubCategoryCode { get; set; }
        public string? SubCategoryName { get; set; }
    }
}
