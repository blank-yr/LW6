using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MyWebAPI.Enums;

namespace MyWebAPI.Models;

public class Campaign
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorIban { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public decimal CurrentAmount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime Deadline { get; set; }
    public CampaignStatus Status { get; set; } = CampaignStatus.Draft;

    public List<RewardTier> RewardTiers { get; set; } = new();
    public List<BackerPledge> Pledges { get; set; } = new();
}