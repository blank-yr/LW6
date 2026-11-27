using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MyWebAPI.Models;

public class RewardTier
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    public string CampaignId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MinimumPledgeAmount { get; set; }
    public int? AvailableQuantity { get; set; }
}