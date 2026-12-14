namespace WMS.Models.Response.Attendance
{
    public class AttendanceLogResponse: AttendanceLog
    {
        public string Department { get; set; }
        public string FullName { get; set; }
        public string CodeUser { get; set; }
    }
}
