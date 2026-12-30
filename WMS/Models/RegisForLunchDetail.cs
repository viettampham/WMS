using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class RegisForLunchDetail
{
    public int Id { get; set; }

    public int IdRegis { get; set; }

    public string? Code { get; set; }

    public string? FullName { get; set; }

    public string? Status { get; set; }

    public string? Note { get; set; }

    public string? ImportBy { get; set; }

    public DateTime? ImportDate { get; set; }

    public int? IdImportFile { get; set; }

    public string? Reason { get; set; }
}
