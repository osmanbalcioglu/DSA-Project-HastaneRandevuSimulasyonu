namespace HastaneRandevuSimulasyonu.Models
{
    public enum UserRole
    {
        SuperUser = 1,
        Doctor = 2,
        Patient = 3
    }

    public enum AppointmentStatus
    {
        Scheduled = 1,
        Cancelled = 2,
        Completed = 3
    }
}