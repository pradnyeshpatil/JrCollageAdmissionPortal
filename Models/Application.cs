using System;
using System.ComponentModel.DataAnnotations;
using JuniorCollegeAdmissionSystem.Enums;

namespace JuniorCollegeAdmissionSystem.Models
{
    public class Application
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        [Required]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        [Required]
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ApprovedAt { get; set; }

        public string? ApprovedBy { get; set; } // Admin UserId
        
    }
}