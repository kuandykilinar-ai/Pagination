using System.ComponentModel.DataAnnotations;

namespace Pagination.Models;

public class Student
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Specialty { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ProfileImagePath { get; set; }
}
