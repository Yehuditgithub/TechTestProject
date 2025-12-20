using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskServer.Models;

namespace TaskServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        /// רשימה זמנית בזיכרון לצורך המבחן
        private static List<TaskItem> _tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "ללמוד למבחן", IsCompleted = false },
            new TaskItem { Id = 2, Title = "להכין קפה", IsCompleted = true }
        };

        [HttpGet]
        public ActionResult<IEnumerable<TaskItem>> GetTasks()
        {
            return Ok(_tasks);
        }
    }
}
