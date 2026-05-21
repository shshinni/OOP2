using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OOP2.Data;
using OOP2.DTO;
using OOP2.Models;

namespace OOP2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/student все студенты
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/student/{id} студент по id
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/student добавление нового
        [HttpPost]
        public async Task<ActionResult<Student>> Create([FromBody] CreateStudentRequest request)
        {
            var student = new Student(
                request.Surname,
                request.Name,
                request.Lastname,
                request.Year,
                request.Course,
                request.Grade,
                request.Studno
            );

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                student = student,
                outInfo = student.Out(),
                age = student.Age(),
                role = student.PrintRole(),
                salary = student.Salary()
            });
        }

        [HttpPost("default")]
        public async Task<ActionResult<Student>> CreateDefault()
        {
            var student = new Student();

            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                student = student,
                message = "Студент создан через конструктор по умолчанию"
            });
        }

        // PUT: api/student/{id} обновление студента
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentRequest request)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            student.Set(request.Surname, request.Name, request.Lastname, request.Year, request.Course, request.Grade);
            student.Studno = request.Studno;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/student/{id} удаление студента
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/student/{id}/out 
        [HttpGet("{id}/out")]
        public async Task<ActionResult<string>> CallOut(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.Out());
        }

        // GET: api/student/{id}/age вычисление возраста
        [HttpGet("{id}/age")]
        public async Task<ActionResult<int>> CallAge(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.Age());
        }

        // GET: api/student/{id}/salary вычление зп
        [HttpGet("{id}/salary")]
        public async Task<ActionResult<double>> CallSalary(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.Salary());
        }

        // GET: api/student/{id}/printrole вывод роли
        [HttpGet("{id}/printrole")]
        public async Task<ActionResult<string>> CallPrintRole(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.PrintRole());
        }

        // GET: api/student/{id}/course возвращение номера курса
        [HttpGet("{id}/course")]
        public async Task<ActionResult<int>> GetCourse(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.Course);
        }

        // GET: api/student/{id}/grade возврашение оценки
        [HttpGet("{id}/grade")]
        public async Task<ActionResult<int>> GetGrade(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.Grade);
        }

        // GET: api/student/{id}/studno возврашение студ номера
        [HttpGet("{id}/studno")]
        public async Task<ActionResult<int>> GetStudno(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.Studno);
        }

        //  стуента в академ
        // POST: api/student/{id}/academic-leave
        [HttpPost("{id}/academic-leave")]
        public async Task<ActionResult<string>> GoAcademicLeave(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            var result = student.GoAcademicLeave();
            await _context.SaveChangesAsync();
            return Ok(result);
        }

        // GET: api/student/{id}/isOnAcademicLeave проверка в акалеме ли студент
        [HttpGet("{id}/isOnAcademicLeave")]
        public async Task<ActionResult<bool>> IsOnAcademicLeave(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            return Ok(student.IsOnAcademicLeave());
        }

        // на след курс перевод
        // POST: api/student/{id}/next-course
        [HttpPost("{id}/next-course")]
        public async Task<ActionResult<string>> NextCourse(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound();

            var result = student.NextCourse();
            await _context.SaveChangesAsync();
            return Ok(result);
        }


    }
}