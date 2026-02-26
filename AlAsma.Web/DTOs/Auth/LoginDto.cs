using System.ComponentModel.DataAnnotations;

namespace AlAsma.Web.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "الكود مطلوب")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
