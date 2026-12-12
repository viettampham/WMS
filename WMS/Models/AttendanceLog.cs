using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class AttendanceLog
{
    public long Id { get; set; }

    public string MachineIp { get; set; } = null!;

    public int MachineNumber { get; set; }

    public string EmployeeCode { get; set; } = null!;

    public int? VerifyMode { get; set; }

    public int? InOutMode { get; set; }

    public DateTime CheckTime { get; set; }

    public int? WorkCode { get; set; }

    public DateTime CreatedAt { get; set; }
}
