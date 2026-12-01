namespace WMS.Models.Response.User
{
    public class UserResponseModal
    {
        public int ID { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Avatar { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; }
        public bool Status { get; set; }
        public DateTime LastLoginAt { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockedUntil { get; set; }
        public int RoleLevel { get; set; }
        public DateTime? CreateAt { get; set; }
        public string CreateBy { get; set; }
        public DateTime? EditAt { get; set; }
        public string EditBy { get; set; }
        public DateTime? DeleteAt { get; set; }
        public string DeleteBy { get; set; }
        public string CCCD { get; set; }
        public string PhongBan { get; set; }
        public string CodeUser { get; set; }
        public string? DirectManagerName { get; set; }
        public string? DirectManagerCode { get; set; }
        public string? CccdAddress { get; set; }
        public DateOnly? CccdDate { get; set; }
    }


    public class PendingAsignee {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
