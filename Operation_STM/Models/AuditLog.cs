using System;
using System.Collections.Generic;

namespace Operation_STM.Models;

public partial class AuditLog
{
    public int AuditId { get; set; }

    public int? UserId { get; set; }

    public string? Action { get; set; }

    public DateOnly? ActionDate { get; set; }

    public virtual User? User { get; set; }
}
