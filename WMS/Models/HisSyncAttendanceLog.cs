using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class HisSyncAttendanceLog
{
    public int Id { get; set; }

    public DateTime? DateSync { get; set; }

    public int? TotalRecordsSync { get; set; }
}
