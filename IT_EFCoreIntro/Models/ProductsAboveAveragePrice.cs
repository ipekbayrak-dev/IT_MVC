using System;
using System.Collections.Generic;

namespace IT_EFCoreIntro.Models;

public partial class ProductsAboveAveragePrice
{
    public string ProductName { get; set; } = null!;

    public decimal? UnitPrice { get; set; }
}
