using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskMngtSystem.Models;

namespace TaskMngtSystem.ViewModels
{
    public class TodoCreate
    {
        [Required, StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public TodoStatus Status { get; set; }

        [Required]
        public TodoPriority Priority { get; set; }

        public string DueDate { get; set; }
    }
}
