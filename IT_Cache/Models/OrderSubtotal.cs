using System;
using System.Collections.Generic;

namespace IT_Cache.Models;

public partial class OrderSubtotal
{
    public int OrderId { get; set; }

    public decimal? Subtotal { get; set; }
}
