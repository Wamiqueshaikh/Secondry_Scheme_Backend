using NuGet.Protocol.Core.Types;

namespace Aspnetcorewebapi.Models
{
    public class UpdateApprovalLevel
    {
        public string MatrixId { get; set; }
        public string ApprovalStatus { get; set; }
        public string UserId { get; set; }
        public string SchemeId {get; set; }
        public string Level { get; set; }
    }
}
