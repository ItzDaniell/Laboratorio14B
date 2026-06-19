namespace Laboratorio14B.Request
{
    public class CourseRequestV1
    {
        public int InstructorID { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int DurationHour { get; set; }
    }
}
