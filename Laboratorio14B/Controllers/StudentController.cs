using Laboratorio14B.Models;
using Laboratorio14B.Request;
using Laboratorio14B.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio14B.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly Context _context;

        public StudentController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<StudentResponseV1> GetAll()
        {
            var students = _context.Students.Where(x => x.IsActive == true).ToList();

            var response = students.Select(student => new StudentResponseV1
            {
                StudentID = student.StudentID,
                Name = student.Name,
                LastName = student.LastName,
                Email = student.Email,
                Telephone = student.Telephone,
                RegisterDate = student.RegisterDate
            }).ToList();

            return response;
        }

        [HttpPost]
        public string Insert(StudentRequestV1 request)
        {
            try
            {
                var student = new Student
                {
                    Name = request.Name,
                    LastName = request.LastName,
                    Email = request.Email,
                    Telephone = request.Telephone,
                    RegisterDate = request.RegisterDate,
                    IsActive = true
                };

                _context.Students.Add(student);
                _context.SaveChanges();
                return "Registro agregado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        [HttpGet("{id}")]
        public StudentResponseV1 GetById(int id)
        {
            var student = _context.Students
                .FirstOrDefault(x => x.StudentID == id && x.IsActive);

            if (student == null)
            {
                return null;
            }

            var response = new StudentResponseV1
            {
                StudentID = student.StudentID,
                Name = student.Name,
                LastName = student.LastName,
                Email = student.Email,
                Telephone = student.Telephone,
                RegisterDate = student.RegisterDate
            };

            return response;
        }
    }
}
