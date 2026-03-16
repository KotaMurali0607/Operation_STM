using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Project
{
    public int ProjectId { get; set; }

    public string? ProjectName { get; set; }

    public int? ManagerId { get; set; }

    public virtual User? Manager { get; set; }

    public virtual ICollection<Sprint> Sprints { get; set; } = new List<Sprint>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}
