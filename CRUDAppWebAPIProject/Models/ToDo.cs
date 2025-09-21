using System;
using System.Collections.Generic;

namespace CRUDAppWebAPIProject.Models;

public partial class ToDo
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public DateOnly? DueDate { get; set; }
}
