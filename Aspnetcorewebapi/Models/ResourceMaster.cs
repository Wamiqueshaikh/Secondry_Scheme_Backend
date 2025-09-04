using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class ResourceMaster
    {
        public string ResourceTransferKey { get; set; } = null!;
        public string? ResourceName { get; set; }
        public string? Code { get; set; }
        public string? ResourceBy { get; set; }
        public string? ResourceType { get; set; }
        public string? TransferVia { get; set; }
    }
}
