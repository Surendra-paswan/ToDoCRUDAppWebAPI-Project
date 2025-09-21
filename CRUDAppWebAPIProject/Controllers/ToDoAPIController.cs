using CRUDAppWebAPIProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUDAppWebAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoAPIController : ControllerBase
    {
        private readonly CodeFirstdbContext context;

        public ToDoAPIController(CodeFirstdbContext context)
        {
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<ToDo>>> GetStudents()
        {
            var data = await context.ToDos.ToListAsync();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ToDo>> GetToDoById(int id)
        {
            var ToDo = await context.ToDos.FindAsync(id);
            if (ToDo == null)
            {
                return NotFound("Student Not Found");
            }
            return ToDo;
        }
        [HttpPost]
        public async Task<ActionResult<ToDo>> Create(ToDo todo)
        {
            await context.ToDos.AddAsync(todo);
            await context.SaveChangesAsync();
            return Ok(todo);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ToDo>> UpdateToDo(int id, ToDo todo)
        {
            if (id != todo.Id)
            {
                return BadRequest();
            }
            context.Entry(todo).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return Ok(todo);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<ToDo>> DeleteToDo(int id)
        {
            var todo = await context.ToDos.FindAsync(id);  
            if (todo == null)
            {
                return NotFound();
            }
            context.ToDos.Remove(todo);                    
            await context.SaveChangesAsync();
            return NoContent();                            
        }

    }
}
