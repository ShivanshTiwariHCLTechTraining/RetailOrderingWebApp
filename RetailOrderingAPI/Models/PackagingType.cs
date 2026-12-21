using System;
using System.Collections.Generic;

namespace RetailOrderingAPI.Models;

public partial class PackagingType
{
    public int PackagingId { get; set; }

    public string PackagingName { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
