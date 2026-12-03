using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class RegisForLunch
{
    public int Id { get; set; }

    public DateOnly? DateRegis { get; set; }

    public string? Department { get; set; }

    public int? Quantity { get; set; }

    public string? Note { get; set; }

    public string? Status { get; set; }

    public string? CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
