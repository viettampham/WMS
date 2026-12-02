using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class CheckInOut
{
    public int UserEnrollNumber { get; set; }

    public DateTime TimeStr { get; set; }

    public DateTime? TimeDate { get; set; }

    public string? OriginType { get; set; }

    public string? NewType { get; set; }

    public string? Source { get; set; }

    public int? MachineNo { get; set; }

    public int? WorkCode { get; set; }

    public string? UserFullCode { get; set; }

    public string? UserFullName { get; set; }
}
