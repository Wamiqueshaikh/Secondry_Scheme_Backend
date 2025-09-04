using System;
using System.Collections.Generic;

namespace Aspnetcorewebapi.Models
{
    public partial class TPointMasterBak
    {
        public long Id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ZoneId { get; set; }
        public int? BranchId { get; set; }
        public int? BatypeId { get; set; }
        public int? DistributorId { get; set; }
        public int? DealerId { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public int? FinishId { get; set; }
        public int? MaterialId { get; set; }
        public string? Rejected { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime? ChangedOn { get; set; }
        public DateTime? RejectedOn { get; set; }
        public string? RejectedBy { get; set; }
        public int? Status { get; set; }
        public string? PointId { get; set; }
        public decimal? Points { get; set; }
        public int? Sequence { get; set; }
        public string? Customer { get; set; }
    }
}
