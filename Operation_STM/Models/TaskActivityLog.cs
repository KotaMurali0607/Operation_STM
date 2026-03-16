using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class TaskActivityLog
{
    public int LogId { get; set; }

    public int? TaskId { get; set; }

    public string? Status { get; set; }

    public DateOnly? LogDate { get; set; }

    public virtual Task? Task { get; set; }
}
