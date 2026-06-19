namespace Laboratorio14B.Models
{
    public class Student
    {
        public int StudentID { get; set; }

        public string Name { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string Telephone { get; set; }

        public DateTime RegisterDate { get; set; }

        public bool IsActive { get; set; }
    }
}
