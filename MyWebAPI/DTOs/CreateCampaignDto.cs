namespace MyWebAPI.DTOs;

public class CreateCampaignDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorIban { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public int DurationDays { get; set; }
    public List<CreateRewardTierDto> RewardTiers { get; set; } = new();
}