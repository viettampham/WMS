using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class DocumentCtpat
{
    public int Id { get; set; }

    public string? DocumentTitle { get; set; }

    public string? PathDocument { get; set; }

    public string? Note { get; set; }

    public string? Department { get; set; }

    public DateTime? DateAdded { get; set; }

    public string? AddedBy { get; set; }
}
