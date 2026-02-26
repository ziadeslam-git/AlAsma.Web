namespace AlAsma.Web.DTOs;

public class SaleViewModel
{
    public int Id { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorCode { get; set; } = string.Empty;
    public decimal SalePrice { get; set; }
    public decimal BasicExpenses { get; set; }
    public decimal TotalAmount { get; set; }
    public int Quantity { get; set; }
    public string StoreLocation { get; set; } = string.Empty;
    public string SaleDate { get; set; } = string.Empty;
}
