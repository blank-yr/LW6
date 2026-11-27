using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MyWebAPI.DTOs;
using MyWebAPI.Enums;
using MyWebAPI.Models;
using MyWebAPI.Services;
using MyWebAPI.Settings;
using MyWebAPI.Tests.Integration;
using Xunit;

namespace MyWebAPI.Tests;

public class Task4_CampaignsControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly IMongoCollection<Campaign> _campaignCollection;

    public const string SeedCampaignId = "673c00000000000000000001";
    public const string SeedTierId = "673c00000000000000000002";
    public const string NonExistingId = "673c00000000000000000999";

    public Task4_CampaignsControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        var jwtSettings = new JwtSettings
        {
            Secret = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
            Issuer = "MyWebAPI",
            Audience = "MyWebAPIUsers",
            AccessTokenExpirationMinutes = 60
        };
        var tokenService = new TokenService(Options.Create(jwtSettings));
        var token = tokenService.GenerateAccessToken(new User { Id = "admin-1", Email = "admin@test.com", Role = "Admin" });
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var database = factory.TestDatabase ?? 
            new MongoClient().GetDatabase("CrowdfundingTestDb");
        _campaignCollection = database.GetCollection<Campaign>("Campaigns");
    }

    public async Task InitializeAsync()
    {
        await _campaignCollection.DeleteManyAsync(_ => true);

        var seedCampaign = new Campaign
        {
            Id = SeedCampaignId,
            Title = "Стартова ініціатива",
            Description = "Опис тестової кампанії для інтеграційного тестування",
            AuthorIban = "UA" + new string('1', 26),
            TargetAmount = 50000,
            CurrentAmount = 1000,
            Status = CampaignStatus.Active,
            CreatedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(20),
            RewardTiers = new List<RewardTier>
            {
                new()
                {
                    Id = SeedTierId,
                    Title = "Стікери",
                    MinimumPledgeAmount = 100,
                    AvailableQuantity = 10
                },
                new()
                {
                    Id = "673c00000000000000000003",
                    Title = "Футболка",
                    MinimumPledgeAmount = 500,
                    AvailableQuantity = 5
                }
            }
        };

        await _campaignCollection.InsertOneAsync(seedCampaign);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetAll_ReturnsSuccessAndListWithSeededCampaign()
    {
        var response = await _client.GetAsync("/api/campaigns");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var campaigns = await response.Content.ReadFromJsonAsync<List<CampaignResponseDto>>();
        Assert.NotNull(campaigns);
        Assert.NotEmpty(campaigns);
        Assert.Contains(campaigns, c => c.Id == SeedCampaignId);
    }

    [Fact]
    public async Task GetById_ExistingCampaign_Returns200AndCampaignDto()
    {
        var response = await _client.GetAsync($"/api/campaigns/{SeedCampaignId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var campaign = await response.Content.ReadFromJsonAsync<CampaignResponseDto>();
        Assert.NotNull(campaign);
        Assert.Equal(SeedCampaignId, campaign.Id);
        Assert.Equal("Стартова ініціатива", campaign.Title);
    }

    [Fact]
    public async Task GetById_NonExistingId_Returns404NotFound()
    {
        var response = await _client.GetAsync($"/api/campaigns/{NonExistingId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidCampaign_Returns201AndPersistsInDatabase()
    {
        var newDto = new CreateCampaignDto
        {
            Title = "Інтеграційний проєкт для перевірки",
            Description = "Створення унікального пристрою з перевіркою валідації",
            AuthorIban = "UA" + new string('7', 26),
            TargetAmount = 30000,
            DurationDays = 20,
            RewardTiers = new List<CreateRewardTierDto>
            {
                new() { Title = "Подяка", Description = "Електронний лист", MinimumPledgeAmount = 100 },
                new() { Title = "Пристрій", Description = "Готовий гаджет", MinimumPledgeAmount = 1500 }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/campaigns", newDto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CampaignResponseDto>();
        Assert.NotNull(created);
        Assert.False(string.IsNullOrWhiteSpace(created.Id));
        Assert.Equal(newDto.Title, created.Title);

        var dbCampaign = await _campaignCollection.Find(c => c.Id == created.Id).FirstOrDefaultAsync();
        Assert.NotNull(dbCampaign);
        Assert.Equal(newDto.Title, dbCampaign.Title);
        Assert.Equal(30000, dbCampaign.TargetAmount);
    }

    [Fact]
    public async Task MakePledge_ValidData_Returns200AndUpdatesCurrentAmountInDatabase()
    {
        var pledgeDto = new CreatePledgeDto
        {
            CampaignId = SeedCampaignId,
            RewardTierId = SeedTierId,
            Amount = 500,
            BackerEmail = "test@integration.com",
            BackerPhone = "+380671112233"
        };

        var response = await _client.PostAsJsonAsync("/api/campaigns/pledge", pledgeDto);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await _campaignCollection.Find(c => c.Id == SeedCampaignId).FirstOrDefaultAsync();
        Assert.NotNull(updated);
        Assert.Equal(1500, updated.CurrentAmount);
    }

    [Fact]
    public async Task MakePledge_NonExistingCampaign_Returns404NotFound()
    {
        var pledgeDto = new CreatePledgeDto
        {
            CampaignId = NonExistingId,
            Amount = 100,
            BackerEmail = "test@integration.com",
            BackerPhone = "+380671112233"
        };

        var response = await _client.PostAsJsonAsync("/api/campaigns/pledge", pledgeDto);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingCampaign_Returns204NoContentAndRemovesFromDb()
    {
        var response = await _client.DeleteAsync($"/api/campaigns/{SeedCampaignId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var dbCampaign = await _campaignCollection.Find(c => c.Id == SeedCampaignId).FirstOrDefaultAsync();
        Assert.Null(dbCampaign);
    }

    [Fact]
    public async Task Delete_NonExistingCampaign_Returns404NotFound()
    {
        var response = await _client.DeleteAsync($"/api/campaigns/{NonExistingId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
