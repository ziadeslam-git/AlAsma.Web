using System.ComponentModel.DataAnnotations;

namespace AlAsma.Web.DTOs;

public class SaleCreateDto
{
    [Required(ErrorMessage = "اسم الكتاب مطلوب")]
    [MaxLength(300)]
    public string BookTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "كود الكاتب مطلوب")]
    [MaxLength(50)]
    public string AuthorCode { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
    public decimal SalePrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal BasicExpenses { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "الكمية 1 على الأقل")]
    public int Quantity { get; set; }

    [MaxLength(200)]
    public string StoreLocation { get; set; } = string.Empty;
}
