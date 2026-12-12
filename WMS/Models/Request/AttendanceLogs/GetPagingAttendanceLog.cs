namespace WMS.Models.Request.AttendanceLogs
{
    public class GetPagingAttendanceLog:PagingRequest
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
