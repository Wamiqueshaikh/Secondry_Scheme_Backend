using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class MatrixUser
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailId { get; set; }
    }
}
