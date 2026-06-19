namespace Laboratorio14B.Models
{
    public class Course
    {
        public int CourseID { get; set; }

        public int InstructorID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int DurationHour { get; set; }

        public bool IsActive { get; set; }

        public Instructor Instructor { get; set; }
    }
}
