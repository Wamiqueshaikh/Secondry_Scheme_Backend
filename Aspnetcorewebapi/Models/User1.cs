using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class User1
    {
        public int Id { get; set; }
        public string? Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string? Role { get; set; }
        public string? EmployeeType { get; set; }
        public string? EmailId { get; set; }
        public bool? Active { get; set; }
    }
}
