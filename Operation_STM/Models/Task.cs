using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Task
{
    public int TaskId { get; set; }

    public int? ProjectId { get; set; }

    public int? SprintId { get; set; }

    public int? AssignedTo { get; set; }

    public string? Priority { get; set; }

    public string? Status { get; set; }

    public DateOnly? DueDate { get; set; }

    public virtual User? AssignedToNavigation { get; set; }

    public virtual Project? Project { get; set; }

    public virtual Sprint? Sprint { get; set; }

    public virtual ICollection<TaskActivityLog> TaskActivityLogs { get; set; } = new List<TaskActivityLog>();

    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
