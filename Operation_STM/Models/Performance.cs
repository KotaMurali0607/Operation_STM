using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Performance
{
    public int PerformanceId { get; set; }

    public int? UserId { get; set; }

    public int? Score { get; set; }

    public string? Feedback { get; set; }

    public virtual User? User { get; set; }
}
