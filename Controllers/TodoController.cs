using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly TodoDbContext _context;

    public TodoController(TodoDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Todo>> GetTodos()
    {
        var todos = _context.Todos.ToList();
        return Ok(todos);
    }

    [HttpGet("{id}")]
    public ActionResult<Todo> GetTodo(int id)
    {
        var todo = _context.Todos.Find(id);
        if (todo == null)
            return NotFound();
        return Ok(todo);
    }

    [HttpPost]
    public ActionResult<Todo> CreateTodo([FromBody] CreateTodoRequest request)
    {
        var todo = new Todo
        {
            Title = request.Title,
            Description = request.Description,
            IsCompleted = false
        };

        _context.Todos.Add(todo);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, todo);
    }

    [HttpPut("{id}")]
    public ActionResult<Todo> UpdateTodo(int id, [FromBody] UpdateTodoRequest request)
    {
        var todo = _context.Todos.Find(id);
        if (todo == null)
            return NotFound();

        todo.Title = request.Title ?? todo.Title;
        todo.Description = request.Description ?? todo.Description;
        todo.IsCompleted = request.IsCompleted ?? todo.IsCompleted;

        _context.SaveChanges();
        return Ok(todo);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteTodo(int id)
    {
        var todo = _context.Todos.Find(id);
        if (todo == null)
            return NotFound();

        _context.Todos.Remove(todo);
        _context.SaveChanges();
        return NoContent();
    }
}

public class CreateTodoRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class UpdateTodoRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? IsCompleted { get; set; }
}
