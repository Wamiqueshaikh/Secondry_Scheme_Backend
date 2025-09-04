using System.Threading.Channels;

namespace Aspnetcorewebapi.Models
{
    public class RequestedData
    {
        public string RequestID { get; set; }
        public string PayoutID  { get; set; }
        public string DistributionChannel { get; set; }
        public string DivisionCustomer  { get; set; }
        public string Customer { get; set; }
        public string Plant { get; set; }
        public string LineItem  { get; set; }
        public string Material { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public string PayoutAmount  { get; set; }
        public string SchemeId  { get; set; }
       // public string BACode { get; set; }
        public string RequestDate { get; set; }

       // public string schemeid { get; set; }
        public string SchemeName { get; set; }
        public string bacode { get; set; }
        public string baname { get; set; }
        public string ImpData { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

    }
}
