namespace WMS.Models.Response.Attendance
{
    public class CountThongKeChamCong
    {
        public int CountInMonth { get; set; }
        public int CountToDay { get; set; }
        public int CountLateToDay { get; set; }
        public int CountLateMonth { get; set; }
    }
}
