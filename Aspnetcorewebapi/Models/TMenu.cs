using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TMenu
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = null!;
        public int? SubMenuId { get; set; }
        public int MenuOrder { get; set; }
        public string? MenuUrl { get; set; }
    }
}
