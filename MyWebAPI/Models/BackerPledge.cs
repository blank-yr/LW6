using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MyWebAPI.Enums;

namespace MyWebAPI.Models;

public class BackerPledge
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string CampaignId { get; set; } = string.Empty;
    public string? RewardTierId { get; set; }
    public string BackerEmail { get; set; } = string.Empty;
    public string BackerPhone { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PledgeStatus Status { get; set; } = PledgeStatus.Held;
}