namespace WMS.Models.Request.RegisForLunch
{
    public class DataCountLunchDetail
    {
        public int CountAnTrua { get; set; }
        public int CountKhongDangKy { get; set; }
        public int CountDaCheck { get; set; }
        public int CountAll { get; set; }
    }

    public class GetDataCountLunchDetailReq
    {
        public DateOnly DateRegis { get; set; }
    }
}
