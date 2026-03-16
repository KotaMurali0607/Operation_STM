using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Sprint
{
    public int SprintId { get; set; }

    public int? ProjectId { get; set; }

    public string? SprintName { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual Project? Project { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
