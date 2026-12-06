namespace WMS.Models.Request.RegisForLunch
{
    public class RegisForLunchRequest
    {
        public string Department { get; set; }
        public DateOnly DateRegis { get; set; }
        public string CodeUser { get; set; }
        public IFormFile File { get; set; }
    }
}
