using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TSubMenu
    {
        public int? SubMenuId { get; set; }
        public string? SubMenu { get; set; }
        public int? MenuId { get; set; }
        public int? MenuCheck { get; set; }
        public string? MenuUrl { get; set; }
    }
}
