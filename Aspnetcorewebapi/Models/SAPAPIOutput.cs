namespace Aspnetcorewebapi.Models
{
    public class RetData
    {
        public string Payout_ID { get; set; }
        public string Credit_Memo { get; set; }
        public string Invoice { get; set; }
        public string Error_Type { get; set; }
        public string Error_Message { get; set; }
    }

    public class Root
    {
        // public RetData RetData { get; set; }
        public List<RetData> RetData { get; set; }
    }

}
