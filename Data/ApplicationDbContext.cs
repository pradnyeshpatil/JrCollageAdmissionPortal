using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JuniorCollegeAdmissionSystem.Data;

using JuniorCollegeAdmissionSystem.Models;
using JuniorCollegeAdmissionSystem.Enums;

public class ApplicationDbContext : IdentityDbContext
{
	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

	public DbSet<Course> Courses { get; set; }
	public DbSet<Student> Students { get; set; }
	public DbSet<Application> Applications { get; set; }

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		// Unique constraint for Student.Email
		builder.Entity<Student>()
			.HasIndex(s => s.Email)
			.IsUnique();
    
    builder.Entity<Student>()
      .Property(s => s.DateOfBirth)
      .HasColumnType("timestamp without time zone");

		// Application relationships
		builder.Entity<Application>()
			.HasOne(a => a.Student)
			.WithMany(s => s.Applications)
			.HasForeignKey(a => a.StudentId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.Entity<Application>()
			.HasOne(a => a.Course)
			.WithMany(c => c.Applications)
			.HasForeignKey(a => a.CourseId)
			.OnDelete(DeleteBehavior.Cascade);

		// Enum mapping for ApplicationStatus
		builder.Entity<Application>()
			.Property(a => a.Status)
			.HasConversion<int>();

		// Check constraint for AvailableSeats >= 0
		builder.Entity<Course>()
			.HasCheckConstraint("CK_Course_AvailableSeats_NonNegative", "\"AvailableSeats\" >= 0");
	}
}
