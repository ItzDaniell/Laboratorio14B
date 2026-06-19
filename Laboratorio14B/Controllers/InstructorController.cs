using Laboratorio14B.Models;
using Laboratorio14B.Request;
using Laboratorio14B.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Laboratorio14B.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly Context _context;

        public InstructorController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<InstructorResponseV1> GetAll()
        {
            var instructors = _context.Instructors.Where(x => x.IsActive == true).ToList();

            var response = instructors.Select(instructor => new InstructorResponseV1
            {
                InstructorID = instructor.InstructorID,
                Name = instructor.Name,
                LastName = instructor.LastName,
                Speciality = instructor.Speciality,
                Email = instructor.Email,
            }).ToList();

            return response;
        }

        [HttpPost]
        public string Insert(InstructorRequestV1 request)
        {
            try
            {
                var instructor = new Instructor
                {
                    Name = request.Name,
                    LastName = request.LastName,
                    Speciality = request.Speciality,
                    Email = request.Email,
                    IsActive = true
                };

                _context.Instructors.Add(instructor);
                _context.SaveChanges();
                return "Registro agregado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        [HttpGet("{id}")]
        public InstructorResponseV1 GetById(int id)
        {
            var instructor = _context.Instructors
                .FirstOrDefault(x => x.InstructorID == id && x.IsActive);

            if (instructor == null)
            {
                return null;
            }

            var response = new InstructorResponseV1
            {
                InstructorID = instructor.InstructorID,
                Name = instructor.Name,
                LastName = instructor.LastName,
                Speciality = instructor.Speciality,
                Email = instructor.Email
            };

            return response;
        }
    }
}
