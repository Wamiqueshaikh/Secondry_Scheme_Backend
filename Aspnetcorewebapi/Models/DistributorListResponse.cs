namespace Aspnetcorewebapi.Models
{
    public class DistributorListResponse
    {
        public List<DistributorList>? Distributors { get; set; }
        public int? TotalCount { get; set; }
    }
}
