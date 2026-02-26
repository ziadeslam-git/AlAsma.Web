namespace AlAsma.Web.DTOs;

public class AuthorViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal BasicFees { get; set; }
    public DateTime? ContractStart { get; set; }
    public DateTime? ContractEnd { get; set; }
    public string ContractStatus { get; set; } = string.Empty;
    public int? DaysRemaining { get; set; }
    public string AddedDate { get; set; } = string.Empty;
    public int SalesCount { get; set; }
}
