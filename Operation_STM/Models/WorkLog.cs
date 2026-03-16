using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class WorkLog
{
    public int LogId { get; set; }

    public int? UserId { get; set; }

    public int? TaskId { get; set; }

    public decimal? WorkHours { get; set; }

    public DateOnly? WorkDate { get; set; }

    public virtual Task? Task { get; set; }

    public virtual User? User { get; set; }
}
