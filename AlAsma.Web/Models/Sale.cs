namespace AlAsma.Web.Models;

public class Sale : BaseEntity
{
    public string BookTitle { get; set; } = string.Empty;
    public int AuthorId { get; set; }
    public decimal SalePrice { get; set; }
    public decimal BasicExpenses { get; set; }

    /// يُحسب في الـ Service فقط — لا يُقبل من الـ Frontend
    public decimal TotalAmount { get; set; }

    public int Quantity { get; set; }
    public string StoreLocation { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; } = DateTime.Now;

    // Navigation
    public Author Author { get; set; } = null!;
}