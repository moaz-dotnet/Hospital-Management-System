namespace Hospital_Management_System.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string Img { get; set; }

        // علاقة: الدكتور الواحد يمكن أن يكون له عدة حجوزات
        public List<Appointment> Appointments { get; set; }
    }
}
