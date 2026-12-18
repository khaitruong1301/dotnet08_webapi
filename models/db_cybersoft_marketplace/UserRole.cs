using System;
using System.Collections.Generic;

namespace be_webapi.models.db_cybersoft_marketplace;

public partial class UserRole
{
    public Guid UserId { get; set; }

    public int RoleId { get; set; }

    public string? Desc { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
