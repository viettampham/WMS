using System;
using System.Collections.Generic;

namespace WMS.Models;

public partial class AutoCreateLunch
{
    public int Id { get; set; }

    public DateOnly? DateLunch { get; set; }

    public DateTime? CreateTime { get; set; }

    public int? Quantity { get; set; }
}
