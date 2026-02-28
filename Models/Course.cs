using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JuniorCollegeAdmissionSystem.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int TotalSeats { get; set; }

        [Required]
        public int AvailableSeats { get; set; }

        [Required]
        [Range(0, 100)]
        public double CutoffPercentage { get; set; }

        [Required]
        public string AcademicYear { get; set; }

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}