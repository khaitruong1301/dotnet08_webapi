using System;
using System.Collections.Generic;

namespace be_webapi.models.db_cybersoft_marketplace;

public partial class Role
{
    public int Id { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
