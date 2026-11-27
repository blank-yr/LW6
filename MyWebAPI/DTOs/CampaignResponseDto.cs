using MyWebAPI.Enums;

namespace MyWebAPI.DTOs;

public class CampaignResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorIban { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime Deadline { get; set; }
    public CampaignStatus Status { get; set; }
    public List<RewardTierResponseDto> RewardTiers { get; set; } = new();
    public List<PledgeResponseDto> Pledges { get; set; } = new();
}
