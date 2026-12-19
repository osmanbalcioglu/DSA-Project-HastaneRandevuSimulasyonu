namespace HastaneRandevuSimulasyonu.Models
{
    public class WaitlistEntry
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public DateTime SlotStartTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsOfferSent { get; set; }
    }
}