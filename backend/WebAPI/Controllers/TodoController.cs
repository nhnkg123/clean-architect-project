using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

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
    [Authorize]
    public async Task<IActionResult> Get()
        => Ok(await _service.GetAll());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Post([FromBody] string title)
    {
        await _service.Add(title);
        return Ok();
    }
}