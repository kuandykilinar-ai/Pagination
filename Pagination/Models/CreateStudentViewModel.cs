using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Pagination.Models;

public class CreateStudentViewModel
{
    [Required(ErrorMessage = "Атын енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегін енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығын енгізіңіз.")]
    [StringLength(150)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Display(Name = "Профиль суреті (JPEG немесе PNG, ең көбі 2 МБ)")]
    public IFormFile? ProfileImage { get; set; }
}
