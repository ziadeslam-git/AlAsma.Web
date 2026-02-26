using AlAsma.Web.Models; // ← مهم جداً

namespace AlAsma.Web.Models;

public class Author : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime? ContractStart { get; set; }
    public DateTime? ContractEnd { get; set; }
    public decimal BasicFees { get; set; }
    public bool IsAdmin { get; set; } = false;

    // ✅ لازم تكون موجودة
    public ICollection<Sale> Sales { get; set; } = [];

    public string ContractStatus
    {
        get
        {
            if (ContractEnd is null) return "غير محدد";
            var remaining = (ContractEnd.Value - DateTime.Now).TotalDays;
            if (remaining <= 0) return "منتهي";
            if (remaining <= 20) return "ينتهي قريباً";
            return "نشط";
        }
    }

    public int? DaysRemaining
    {
        get
        {
            if (!ContractEnd.HasValue) return null;
            return (int)(ContractEnd.Value - DateTime.Now).TotalDays;
        }
    }
}