using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class Otp
    {
        public int Id { get; set; }
        public string? Otp1 { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
