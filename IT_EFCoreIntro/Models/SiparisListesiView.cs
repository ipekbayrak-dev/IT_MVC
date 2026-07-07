using System;
using System.Collections.Generic;

namespace IT_EFCoreIntro.Models;

public partial class SiparisListesiView
{
    public string CustomerId { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public int OrderId { get; set; }

    public DateTime? OrderDate { get; set; }

    public string? ShipCountry { get; set; }
}
