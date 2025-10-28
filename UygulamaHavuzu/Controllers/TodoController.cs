using Microsoft.AspNetCore.Mvc;
using UygulamaHavuzu.Application.Interfaces;
using UygulamaHavuzu.Domain.Entities;

namespace UygulamaHavuzu.Controllers
{
    public class TodoController : Controller
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

       
        public async Task<IActionResult> Index()
        {
            int userId = GetCurrentUserId();
            var todos = await _todoService.GetAllAsync(userId);
            return View(todos);
        }

      
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Todo todo)
        {
            try
            {
                todo.UserId = GetCurrentUserId();

                if (string.IsNullOrWhiteSpace(todo.Title))
                    return BadRequest("Başlık boş olamaz.");

                todo.IsCompleted = false;

                await _todoService.AddAsync(todo);
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata Mesajı: " + ex.Message);

                Exception inner = ex.InnerException;
                while (inner != null)
                {
                    Console.WriteLine("İç Hata: " + inner.Message);
                    inner = inner.InnerException;
                }

                return StatusCode(500, new { error = ex.Message, innerErrors = GetInnerMessages(ex) });
            }
        }

        private List<string> GetInnerMessages(Exception ex)
        {
            var messages = new List<string>();
            var inner = ex.InnerException;
            while (inner != null)
            {
                messages.Add(inner.Message);
                inner = inner.InnerException;
            }
            return messages;
        }

      
        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            await _todoService.DeleteAsync(id);
            return Ok();
        }


        private int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("userid") ?? 0;
        }
    }
}
