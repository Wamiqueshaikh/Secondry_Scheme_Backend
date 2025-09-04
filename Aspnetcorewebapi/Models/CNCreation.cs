using Newtonsoft.Json;
using System.Xml.Linq;

namespace Aspnetcorewebapi.Models
{
    public class RequstedCN
    {
        public string RequestedId { get; set; }
        public string SalesOrganisation { get; set; }
        public string DistributionChannel { get; set; }
        public string DivisionCustomer { get; set; }
        public string Customer { get; set; }
        public string Plant { get; set; }
        public string Line_Item { get; set; }
        public string Material { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public string ConditionAmount { get; set; }
        public string CustomerReference { get; set; }
        public string TextId { get; set; }

        public string schemeid { get; set; }
        public string SchemeName { get; set; }
        public string BACode { get; set; }
        public string BAName { get; set; }
        public string Qty { get; set; }
        public string Net_Amounts { get; set; }
        public string ItremBrndGrp { get; set; }
    }

    public class CNCreated
    {
        public string Payout_ID { get; set; }
        public string Line_Item { get; set; }
        public string Sales_Org { get; set; }
        public string Dist_Channel { get; set; }
        public string Division { get; set; }
        public string Customer { get; set; }
        public string Plant { get; set; }
        public string Material { get; set; }
        public string Quantity { get; set; }

        public string Condition_Amount { get; set; }
        public string Header_Text { get; set; }

        public string schemeid { get; set; }
        public string SchemeName { get; set; }
        public string bacode { get; set; }
        public string baname { get; set; }
    }

    public class cToken
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }
    }
}
