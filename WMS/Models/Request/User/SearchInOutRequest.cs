namespace WMS.Models.Request.User
{
    public class SearchInOutRequest: PagingRequest
    {
        public string Code { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }
}
