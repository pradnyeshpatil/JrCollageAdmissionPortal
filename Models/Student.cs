using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JuniorCollegeAdmissionSystem.Models
{
  public class Student
  {
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string FatherName { get; set; } = string.Empty;

    [Required]
    public string MotherName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public string Gender { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Mobile { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(0, 100)]
    public double TenthPercentage { get; set; }

    [Required]
    public string Board { get; set; } = string.Empty;

    [Required]
    public string SchoolName { get; set; } = string.Empty;

    [Required]
    public int YearOfPassing { get; set; }

    public ICollection<Application> Applications { get; set; } = new List<Application>();
  }
}