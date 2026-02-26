using System.ComponentModel.DataAnnotations;

namespace AlAsma.Web.DTOs;

public class AuthorUpdateDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم المؤلف مطلوب")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "الكود مطلوب")]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    /// لو فارغة → محتفظين بكلمة المرور القديمة
    public string? NewPassword { get; set; }

    public DateTime? ContractStart { get; set; }
    public DateTime? ContractEnd { get; set; }

    [Range(0, double.MaxValue)]
    public decimal BasicFees { get; set; }
}
