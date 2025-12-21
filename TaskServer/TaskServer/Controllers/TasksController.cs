using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new[] {
        new { id = 1, title = "ללמוד לאנגולר", isCompleted = false },
        new { id = 2, title = "הפרויקט עובד!", isCompleted = true }
    });
}