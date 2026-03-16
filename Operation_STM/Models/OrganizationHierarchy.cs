using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class OrganizationHierarchy
{
    public int HierarchyId { get; set; }

    public int? ManagerId { get; set; }

    public int? TeamLeadId { get; set; }

    public int? EmployeeId { get; set; }

    public virtual User? Employee { get; set; }

    public virtual User? Manager { get; set; }

    public virtual User? TeamLead { get; set; }
}
