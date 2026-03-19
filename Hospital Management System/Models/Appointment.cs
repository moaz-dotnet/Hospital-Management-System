namespace Hospital_Management_System.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }

        // الربط مع جدول الدكتور
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
    }
}
