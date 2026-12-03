namespace WMS.Models.Request.RegisForLunch
{
    public class RegisForLunchRequest
    {
        public string Department { get; set; }
        public DateOnly DateRegis { get; set; }
        public int Quantity { get; set; }
        public string CodeUser { get; set; }
    }
}
