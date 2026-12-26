using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class WorkShift
{
    public int Id { get; set; }

    public string ShiftCode { get; set; } = null!;

    public string ShiftName { get; set; } = null!;

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public bool IsOvernight { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public TimeOnly? StartCheckIn { get; set; }

    public TimeOnly? EndCheckIn { get; set; }

    public TimeOnly? StartCheckOut { get; set; }

    public TimeOnly? EndCheckOut { get; set; }
}
