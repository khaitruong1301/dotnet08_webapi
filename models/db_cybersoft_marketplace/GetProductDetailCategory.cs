using System;
using System.Collections.Generic;

namespace be_webapi.models.db_cybersoft_marketplace;

public partial class GetProductDetailCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal DisplayPrice { get; set; }

    public string CategoryName { get; set; } = null!;
}
