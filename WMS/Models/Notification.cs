using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class Notification
{
    public int Id { get; set; }

    public string? MenuName { get; set; }

    public string? PendingCode { get; set; }

    public string? MessageText { get; set; }

    public DateTime? TimeNotice { get; set; }

    public string? SenderCode { get; set; }

    public string? SenderName { get; set; }

    public bool? IsRead { get; set; }
}
