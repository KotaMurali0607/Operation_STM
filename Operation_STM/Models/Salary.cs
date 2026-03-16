using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Salary
{
    public int SalaryId { get; set; }

    public int? UserId { get; set; }

    public string? SalaryType { get; set; }

    public decimal? Amount { get; set; }

    public virtual User? User { get; set; }
}
