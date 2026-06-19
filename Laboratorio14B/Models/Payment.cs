namespace Laboratorio14B.Models
{
    public class Payment
    {
        public int PaymentID { get; set; }

        public int EnrollmentID { get; set; }

        public decimal Mount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentType { get; set; }

        public string PaymentState { get; set; }

        public Enrollment Enrollment { get; set; }
    }
}
