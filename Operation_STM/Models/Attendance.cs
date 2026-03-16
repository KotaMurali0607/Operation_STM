using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public int? UserId { get; set; }

    public DateOnly? Date { get; set; }

    public string? Status { get; set; }

    public virtual User? User { get; set; }
}
