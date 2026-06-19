using Laboratorio14B.Models;
using Laboratorio14B.Request;
using Laboratorio14B.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Laboratorio14B.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly Context _context;

        public CourseController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<CourseResponseV1> GetAll()
        {
            var courses = _context.Courses
                .Include(c => c.Instructor)
                .ToList();

            var response = courses.Select(course => new CourseResponseV1
            {
                CourseID = course.CourseID,
                Name = course.Name,
                Description = course.Description,
                Price = course.Price,
                DurationHour = course.DurationHour,

                Instructor = course.Instructor == null ? null : new InstructorResponseV1
                {
                    InstructorID =course.Instructor.InstructorID,
                    Name = course.Instructor.Name,
                    LastName = course.Instructor.LastName,
                    Speciality = course.Instructor.Speciality,
                    Email = course.Instructor.Email,
                }
            }).ToList();

            return response;
        }

        [HttpPost]
        public string InsertCourse(CourseRequestV1 request)
        {
            try
            {
                if (request == null ||
                    string.IsNullOrEmpty(request.Name) ||
                    request.InstructorID <= 0)
                {
                    return "Datos inválidos";
                }

                var instructor = _context.Instructors
                    .FirstOrDefault(x => x.InstructorID == request.InstructorID && x.IsActive);

                if (instructor == null)
                {
                    return "El instructor no existe o esta inactivo";
                }

                var course = new Course
                {
                    InstructorID = request.InstructorID,
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    DurationHour = request.DurationHour,
                    IsActive = true
                };

                _context.Courses.Add(course);
                _context.SaveChanges();

                return "Curso registrado correctamente";
            }
            catch (Exception ex)
            {
                return "Error al registrar el curso: " + ex.Message;
            }
        }

        [HttpGet("{id}")]
        public CourseResponseV1 GetById(int id)
        {
            var course = _context.Courses
                .Include(x => x.Instructor)
                .FirstOrDefault(x => x.CourseID == id && x.IsActive);

            if (course == null)
            {
                return null;
            }

            var response = new CourseResponseV1
            {
                CourseID = course.CourseID,
                Name = course.Name,
                Description = course.Description,
                Price = course.Price,
                DurationHour = course.DurationHour,

                Instructor = course.Instructor == null ? null : new InstructorResponseV1
                {
                    InstructorID = course.Instructor.InstructorID,
                    Name = course.Instructor.Name,
                    LastName = course.Instructor.LastName,
                    Speciality = course.Instructor.Speciality,
                    Email = course.Instructor.Email,
                }
            };

            return response;
        }
    }
}
