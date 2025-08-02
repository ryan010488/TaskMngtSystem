using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskMngtSystem.Models
{

    public enum TodoStatus
    {
        Todo,
        InProgress,
        Done
    }

    public enum TodoPriority
    {
        Low,
        Medium,
        High
    }

}
