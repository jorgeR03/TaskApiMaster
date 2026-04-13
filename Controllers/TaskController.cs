using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskApi.Data;
using TaskApi.Models;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TaskController(AppDbContext db)
        {
            _db = db;
        }

        // Lee el ID del usuario desde el claim "sub" del JWT, que se estableció al generar el token en AuthController
        private int GetUserId()
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                   ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return int.Parse(sub!);
        }

        // GET api/task — solo las tareas del usuario autenticado, las demas no las podra ver ya que no tiene el acceso. 
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            int userId = GetUserId();

            var tasks = await _db.Tasks
                .Where(t => t.UserId == userId)
                .Select(t => new { t.Id, t.Title, t.IsCompleted })
                .ToListAsync();

            return Ok(tasks);
        }

        // GET api/task/{id} — solo si la tarea pertenece al usuario autenticado
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            int userId = GetUserId();

            var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task is null)
                return NotFound(new { message = "Tarea no encontrada." });

            return Ok(new { task.Id, task.Title, task.IsCompleted });
        }

        // POST api/task — crear tarea para el usuario autenticado
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaskRequest request)
        {
            int userId = GetUserId();

            var task = new TaskItem
            {
                Title       = request.Title,
                IsCompleted = false,
                UserId      = userId
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = task.Id }, new { task.Id, task.Title, task.IsCompleted });
        }

        // PUT api/task/{id} — actualizar titulo, solo si es propietario de la tarea
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskRequest request)
        {
            int userId = GetUserId();

            var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task is null)
                return NotFound(new { message = "Tarea no encontrada." });

            task.Title = request.Title;
            await _db.SaveChangesAsync();

            return Ok(new { task.Id, task.Title, task.IsCompleted });
        }

        // PATCH api/task/{id}/completar — marcar como completada, solo si es propietario de la tarea
        [HttpPatch("{id}/completar")]
        public async Task<IActionResult> Completar(int id)
        {
            int userId = GetUserId();

            var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task is null)
                return NotFound(new { message = "Tarea no encontrada." });

            task.IsCompleted = true;
            await _db.SaveChangesAsync();

            return Ok(new { task.Id, task.Title, task.IsCompleted });
        }

        // DELETE api/task/{id} — eliminar, solo si es el propietario de la tarea
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetUserId();

            var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (task is null)
                return NotFound(new { message = "Tarea no encontrada." });

            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }

    // Necesario para resolver el nombre del claim en el metodo GetUserId, ya que al generar el token en AuthController se establecio el claim "sub" con el ID del usuario. 
    internal static class JwtRegisteredClaimNames
    {
        public const string Sub = "sub";
    }
}
