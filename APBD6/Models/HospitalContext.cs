using Microsoft.EntityFrameworkCore;

namespace APBD6.Models;

public class HospitalContext : DbContext
{
    public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Admission> Admissions { get; set; }
    public DbSet<BedAssignment> BedAssignments { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<BedType> BedTypes { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Ward> Wards { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BedAssignment>(entity =>
        {
            entity.Property(e => e.From).HasColumnName("From");
            entity.Property(e => e.To).HasColumnName("To");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.Property(e => e.Pesel).IsFixedLength().HasMaxLength(11);
        });

        modelBuilder.Entity<Admission>(entity =>
        {
            entity.Property(e => e.PatientPesel).IsFixedLength().HasMaxLength(11);
        });

        modelBuilder.Entity<BedAssignment>(entity =>
        {
            entity.Property(e => e.PatientPesel).IsFixedLength().HasMaxLength(11);
        });
    }
}
