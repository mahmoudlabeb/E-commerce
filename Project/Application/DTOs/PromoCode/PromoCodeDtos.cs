namespace Project.Application.DTOs.PromoCode;

public class PromoCodeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int MaxUsage { get; set; }
    public int CurrentUsage { get; set; }
    public bool IsActive { get; set; }
    public bool IsValid { get; set; }
}

public class CreatePromoCodeDto
{
    public string Code { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int MaxUsage { get; set; }
}

public class UpdatePromoCodeDto : CreatePromoCodeDto
{
    public bool IsActive { get; set; }
}
