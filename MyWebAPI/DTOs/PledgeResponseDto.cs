using MyWebAPI.Enums;

namespace MyWebAPI.DTOs;

public class PledgeResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string CampaignId { get; set; } = string.Empty;
    public string? RewardTierId { get; set; }
    public string BackerEmail { get; set; } = string.Empty;
    public string BackerPhone { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PledgeStatus Status { get; set; }
}
