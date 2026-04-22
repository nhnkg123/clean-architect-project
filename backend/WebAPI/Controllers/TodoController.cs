using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/todo")]
public class TodoController : ControllerBase
{
    private readonly TodoService _service;

    public TodoController(TodoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => Ok(await _service.GetAll());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] string title)
    {
        await _service.Add(title);
        return Ok();
    }
}