using Microsoft.EntityFrameworkCore;
using HastaneRandevuSimulasyonu.Models;

namespace HastaneRandevuSimulasyonu.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<DoctorAvailability> DoctorAvailabilities => Set<DoctorAvailability>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<WaitlistEntry> WaitlistEntries => Set<WaitlistEntry>();
        public DbSet<HospitalLocation> HospitalLocations => Set<HospitalLocation>();
        public DbSet<HospitalConnection> HospitalConnections => Set<HospitalConnection>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HospitalConnection>()
                .HasOne(c => c.FromLocation)
                .WithMany()
                .HasForeignKey(c => c.FromLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HospitalConnection>()
                .HasOne(c => c.ToLocation)
                .WithMany()
                .HasForeignKey(c => c.ToLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany()
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany()
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Department)
                .WithMany()
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WaitlistEntry>()
                .HasOne(w => w.Doctor)
                .WithMany()
                .HasForeignKey(w => w.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WaitlistEntry>()
                .HasOne(w => w.Patient)
                .WithMany()
                .HasForeignKey(w => w.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WaitlistEntry>()
                .HasOne(w => w.Department)
                .WithMany()
                .HasForeignKey(w => w.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}