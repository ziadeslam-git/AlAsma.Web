using System.ComponentModel.DataAnnotations;

namespace AlAsma.Web.DTOs;

public class AuthorCreateDto
{
    [Required(ErrorMessage = "اسم المؤلف مطلوب")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "الكود مطلوب")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [MinLength(4, ErrorMessage = "كلمة المرور 4 أحرف على الأقل")]
    public string Password { get; set; } = string.Empty;

    public DateTime? ContractStart { get; set; }
    public DateTime? ContractEnd { get; set; }

    [Range(0, double.MaxValue)]
    public decimal BasicFees { get; set; }
}
