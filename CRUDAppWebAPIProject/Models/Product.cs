using System;
using System.Collections.Generic;

namespace CRUDAppWebAPIProject.Models;

public partial class Product
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public DateTime CreateAt { get; set; }
}
