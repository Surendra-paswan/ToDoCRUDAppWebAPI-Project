using System.ComponentModel.DataAnnotations;

namespace ToDoBlazorApp.Models
{
    public class ToDo
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = null!;
        [Required]
        public string? Description { get; set; }
        [Required]
        public bool IsCompleted { get; set; }
        [Required]
        public DateOnly? DueDate { get; set; }
    }
}
