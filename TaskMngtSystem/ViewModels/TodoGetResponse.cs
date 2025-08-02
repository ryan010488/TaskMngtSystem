using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TaskMngtSystem.Models;

namespace TaskMngtSystem.ViewModels
{
    public class TodoGetResponse
    {
        public List<Todo> List { get; set; }
        public int Count { get; set; }
    }
}
