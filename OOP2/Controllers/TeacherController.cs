using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OOP2.Data;
using OOP2.DTO;
using OOP2.Models;

namespace OOP2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TeacherController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/teacher возврат всех преподов
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Teacher>>> GetAll()
        {
            var teachers = await _context.Teachers.ToListAsync();
            return Ok(teachers);
        }

        // GET: api/teacher/{id} возврат 1 препода
        [HttpGet("{id}")]
        public async Task<ActionResult<Teacher>> GetById(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher);
        }

        // POST: api/teacher создание препода
        [HttpPost]
        public async Task<ActionResult<Teacher>> Create([FromBody] CreateTeacherRequest request)
        {
            var teacher = new Teacher(
                request.Surname,
                request.Name,
                request.Lastname,
                request.Year,
                request.Experience,
                request.Status
            );

            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                teacher = teacher,
                outInfo = teacher.Out(),
                age = teacher.Age(),
                role = teacher.PrintRole(),
                salary = teacher.Salary()
            });
        }

        // PUT: api/teacher/{id} обновление препода
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTeacherRequest request)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            teacher.Set(request.Surname, request.Name, request.Lastname, request.Year, request.Experience, request.Status);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/teacher/{id} удаление препода
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/teacher/{id}/out вывод препода типа "Иванов ИИ стаж такой то"
        [HttpGet("{id}/out")]
        public async Task<ActionResult<string>> CallOut(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.Out());
        }

        // GET: api/teacher/{id}/age вычисление возраста
        [HttpGet("{id}/age")]
        public async Task<ActionResult<int>> CallAge(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.Age());
        }

        // GET: api/teacher/{id}/salary вычисление зарплаты
        [HttpGet("{id}/salary")]
        public async Task<ActionResult<double>> CallSalary(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.Salary());
        }

        // GET: api/teacher/{id}/printrole возврат роли
        [HttpGet("{id}/printrole")]
        public async Task<ActionResult<string>> CallPrintRole(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.PrintRole());
        }

        // GET: api/teacher/{id}/showstatus просмотр статуса
        [HttpGet("{id}/showstatus")]
        public async Task<ActionResult<string>> ShowStatus(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.ShowStatus());
        }

        // повышение в должности ассистент-доцент-профессор
        // POST: api/teacher/{id}/promote
        [HttpPost("{id}/promote")]
        public async Task<ActionResult<string>> Promote(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            var result = teacher.Promote();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = result,
                newStatus = teacher.Status,
                currentExperience = teacher.Experience
            });
        }

        // добавляет год опыта
        // POST: api/teacher/{id}/experience
        [HttpPost("{id}/experience")]
        public async Task<ActionResult<string>> AddYearOfExperience(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            var result = teacher.AddYearOfExperience();
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = result,
                newExperience = teacher.Experience,
                updatedSalary = teacher.Salary()
            });
        }

        // GET: api/teacher/{id}/experience возврат опыта
        [HttpGet("{id}/experience")]
        public async Task<ActionResult<int>> GetExperience(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.Experience);
        }

        // GET: api/teacher/{id}/status возврат статуса
        [HttpGet("{id}/status")]
        public async Task<ActionResult<string>> GetStatus(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null)
                return NotFound();

            return Ok(teacher.Status);
        }
    }
}