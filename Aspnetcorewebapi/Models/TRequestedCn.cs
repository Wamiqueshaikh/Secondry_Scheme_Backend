using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TRequestedCn
    {
        public long Id { get; set; }
        public string? CncreationId { get; set; }
        public string? SalesOrganisation { get; set; }
        public string? DistributionChannel { get; set; }
        public string? DivisionCustomer { get; set; }
        public string? Customer { get; set; }
        public string? Plant { get; set; }
        public string? LineItem { get; set; }
        public string? Material { get; set; }
        public string? Quantity { get; set; }
        public string? Uom { get; set; }
        public string? ConditionAmount { get; set; }
        public string? CustomerReference { get; set; }
        public string? TextId { get; set; }
        public string? CnuniqueId { get; set; }
        public DateTime CreatedOn { get; set; }
        public string? SchemeId { get; set; }
        public string? SchemeName { get; set; }
        public string? BaCode { get; set; }
        public string? Baname { get; set; }
    }
}
