using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int? RoleId { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<OrganizationHierarchy> OrganizationHierarchyEmployees { get; set; } = new List<OrganizationHierarchy>();

    public virtual ICollection<OrganizationHierarchy> OrganizationHierarchyManagers { get; set; } = new List<OrganizationHierarchy>();

    public virtual ICollection<OrganizationHierarchy> OrganizationHierarchyTeamLeads { get; set; } = new List<OrganizationHierarchy>();

    public virtual ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();

    public virtual ICollection<Performance> Performances { get; set; } = new List<Performance>();

    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<Salary> Salaries { get; set; } = new List<Salary>();

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual ICollection<WorkLog> WorkLogs { get; set; } = new List<WorkLog>();
}
