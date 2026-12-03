namespace WMS.Models.Request.RegisForLunch
{
    public class GetRegisForLunchRequest: PagingRequest
    {
        public string Department { get; set; }
        public DateOnly DateRegis { get; set; }
    }

    public class GetRegisForLunchDetail : PagingRequest
    {
        public int IdRegis { get; set; }
        public string Department { get; set; }
    }

    public class GetDsDiemDanhRequest : PagingRequest
    {
        public DateOnly? DateRegis { get; set; }
        public string? FullName { get; set; }
        public string? Department { get; set; }
        public string? Status { get; set; }
    }
}
