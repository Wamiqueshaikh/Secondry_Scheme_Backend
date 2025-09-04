using NuGet.Protocol.Core.Types;

namespace Aspnetcorewebapi.Models
{
    public class Users
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? RoleName { get; set; }
        public string? Email { get; set; }
        public string? msg { get; set; }
    }
}
