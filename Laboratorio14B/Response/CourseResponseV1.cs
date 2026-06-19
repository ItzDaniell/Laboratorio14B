namespace Laboratorio14B.Response
{
    public class CourseResponseV1
    {
        public int CourseID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int DurationHour { get; set; }

        public InstructorResponseV1 Instructor { get; set; }
    }
}
