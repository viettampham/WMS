namespace WMS.Models.Request.User
{
    public class ImportLunchRequest
    {
        public IFormFile File { get; set; }
        public int IdRegis { get; set; }
        public string CodeUser { get; set; }
    }
}
