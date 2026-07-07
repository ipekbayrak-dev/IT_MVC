using System;
using System.Collections.Generic;

namespace IT_EFCoreIntro.Models;

public partial class UrunDetayView
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string CategoryName { get; set; } = null!;

    public string CompanyName { get; set; } = null!;
}
