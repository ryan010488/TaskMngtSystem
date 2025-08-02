using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskMngtSystem.Data;
using TaskMngtSystem.Models;
using TaskMngtSystem.ViewModels;

namespace TaskMngtSystem.Controllers
{
    [Route("api/tasks")]
    [ApiController]
    public class TasksController : Controller
    {
        private readonly TaskMngtSystemContext _db;

        public TasksController(TaskMngtSystemContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<TodoGetResponse>> Get(int? status, int? priority, int page = 1, int pageSize = 5)
        {
            try
            {
                var result = new TodoGetResponse();
                var list = await _db.Todo
                    .Where(m => (status == null || status == -1 || m.Status == (TodoStatus)status) &&
                        (priority == null || priority == -1 || m.Priority == (TodoPriority)priority))
                    .OrderByDescending(o => o.CreatedDate)
                    .Skip((page - 1) * pageSize).Take(pageSize)
                    .ToListAsync();
                var count = await _db.Todo.CountAsync();

                result.List = list;
                result.Count = count;

                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Todo?>> Get(Guid id)
        {
            try
            {
                var todo = await _db.Todo.FirstOrDefaultAsync(m => m.Id == id);

                return Ok(todo);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Post(Todo todo)
        {
            try
            {
                _db.Todo.Add(todo);
                await _db.SaveChangesAsync();

                return Ok(todo.Id);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpPut]
        public async Task<ActionResult<Guid>> Put(Todo todo)
        {
            try
            {
                _db.Attach(todo!).State = EntityState.Modified;

                await _db.SaveChangesAsync();

                return Ok(todo.Id);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<HttpResponse>> Delete(Guid id)
        {
            try
            {
                var todo = await _db.Todo.FirstOrDefaultAsync(m => m.Id == id);

                _db.Todo.Remove(todo!);

                await _db.SaveChangesAsync();

                return Ok();
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.");
            }
        }

    }
}
