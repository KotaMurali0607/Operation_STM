using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Payroll
{
    public int PayrollId { get; set; }

    public int? UserId { get; set; }

    public decimal? TotalHours { get; set; }

    public decimal? FinalSalary { get; set; }

    public virtual User? User { get; set; }
}
