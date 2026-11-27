using AutoMapper;
using Moq;
using MyWebAPI.DTOs;
using MyWebAPI.Enums;
using MyWebAPI.Mapping;
using MyWebAPI.Models;
using MyWebAPI.Repositories;
using MyWebAPI.Services;
using Xunit;

namespace MyWebAPI.Tests;

public class Task2_CrowdfundingServiceTests
{
    private readonly Mock<IRepository<Campaign>> _repositoryMock;
    private readonly IMapper _mapper;
    private readonly CrowdfundingService _service;

    public Task2_CrowdfundingServiceTests()
    {
        _repositoryMock = new Mock<IRepository<Campaign>>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<CrowdfundingProfile>());
        _mapper = config.CreateMapper();
        _service = new CrowdfundingService(_repositoryMock.Object, _mapper);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedCampaigns_AndCallsRepositoryOnce()
    {
        var fakeCampaigns = new List<Campaign>
        {
            new() { Id = "c1", Title = "Campaign 1", TargetAmount = 10000, Status = CampaignStatus.Active },
            new() { Id = "c2", Title = "Campaign 2", TargetAmount = 50000, Status = CampaignStatus.Successful }
        };

        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeCampaigns);

        var result = await _service.GetAllAsync();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Campaign 1", result[0].Title);
        Assert.Equal("Campaign 2", result[1].Title);
        _repositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsCampaignDto()
    {
        var campaignId = "camp-123";
        var fakeCampaign = new Campaign
        {
            Id = campaignId,
            Title = "Еко-ініціатива",
            TargetAmount = 20000,
            Status = CampaignStatus.Active
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaignId)).ReturnsAsync(fakeCampaign);

        var result = await _service.GetByIdAsync(campaignId);

        Assert.NotNull(result);
        Assert.Equal(campaignId, result.Id);
        Assert.Equal("Еко-ініціатива", result.Title);
        _repositoryMock.Verify(r => r.GetByIdAsync(campaignId), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        var nonExistingId = "not-found-id";
        _repositoryMock.Setup(r => r.GetByIdAsync(nonExistingId)).ReturnsAsync((Campaign?)null);

        var result = await _service.GetByIdAsync(nonExistingId);

        Assert.Null(result);
        _repositoryMock.Verify(r => r.GetByIdAsync(nonExistingId), Times.Once);
    }

    [Fact]
    public async Task CreateCampaignAsync_WhenVerifiedByPlatform_SetsStatusActive()
    {
        var dto = new CreateCampaignDto
        {
            Title = "Новий гаджет",
            Description = "Опис інноваційного пристрою",
            AuthorIban = "UA123456789012345678901234567",
            TargetAmount = 100000,
            DurationDays = 30,
            RewardTiers = new List<CreateRewardTierDto>()
        };

        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Campaign>()))
                       .Returns(Task.CompletedTask);

        var result = await _service.CreateCampaignAsync(dto, isVerifiedByPlatform: true);

        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(CampaignStatus.Active, result.Status);
        _repositoryMock.Verify(r => r.CreateAsync(It.Is<Campaign>(c =>
            c.Title == dto.Title &&
            c.Status == CampaignStatus.Active &&
            c.CurrentAmount == 0)), Times.Once);
    }

    [Fact]
    public async Task CreateCampaignAsync_WhenNotVerified_SetsStatusPendingModeration()
    {
        var dto = new CreateCampaignDto
        {
            Title = "Неперевірена кампанія",
            Description = "Опис",
            AuthorIban = "UA000000000000000000000000000",
            TargetAmount = 50000,
            DurationDays = 14,
            RewardTiers = new List<CreateRewardTierDto>()
        };

        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Campaign>()))
                       .Returns(Task.CompletedTask);

        var result = await _service.CreateCampaignAsync(dto, isVerifiedByPlatform: false);

        Assert.Equal(CampaignStatus.PendingModeration, result.Status);
        _repositoryMock.Verify(r => r.CreateAsync(It.Is<Campaign>(c =>
            c.Status == CampaignStatus.PendingModeration)), Times.Once);
    }

    [Fact]
    public async Task MakePledgeAsync_CampaignNotFound_ThrowsKeyNotFoundException()
    {
        var dto = new CreatePledgeDto
        {
            CampaignId = "non-existing",
            Amount = 500,
            BackerEmail = "user@test.com",
            BackerPhone = "+380501112233"
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(dto.CampaignId)).ReturnsAsync((Campaign?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.MakePledgeAsync(dto));
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task MakePledgeAsync_CampaignNotActive_ThrowsInvalidOperationException()
    {
        var campaign = new Campaign
        {
            Id = "camp-closed",
            Status = CampaignStatus.PendingModeration,
            Deadline = DateTime.UtcNow.AddDays(10)
        };

        var dto = new CreatePledgeDto
        {
            CampaignId = campaign.Id,
            Amount = 500,
            BackerEmail = "test@mail.com"
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MakePledgeAsync(dto));
        Assert.Contains("активної", ex.Message);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task MakePledgeAsync_DeadlinePassed_ThrowsInvalidOperationException()
    {
        var campaign = new Campaign
        {
            Id = "camp-expired",
            Status = CampaignStatus.Active,
            Deadline = DateTime.UtcNow.AddDays(-1)
        };

        var dto = new CreatePledgeDto { CampaignId = campaign.Id, Amount = 100 };
        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MakePledgeAsync(dto));
        Assert.Contains("вичерпано", ex.Message);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task MakePledgeAsync_RewardTierNotFound_ThrowsKeyNotFoundException()
    {
        var campaign = new Campaign
        {
            Id = "camp-tier",
            Status = CampaignStatus.Active,
            Deadline = DateTime.UtcNow.AddDays(5),
            RewardTiers = new List<RewardTier>()
        };

        var dto = new CreatePledgeDto
        {
            CampaignId = campaign.Id,
            RewardTierId = "non-existing-tier",
            Amount = 1000
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.MakePledgeAsync(dto));
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task MakePledgeAsync_AmountLessThanRewardMinimum_ThrowsInvalidOperationException()
    {
        var tier = new RewardTier
        {
            Id = "tier-1",
            Title = "Футболка",
            MinimumPledgeAmount = 500,
            AvailableQuantity = 10
        };

        var campaign = new Campaign
        {
            Id = "camp-1",
            Status = CampaignStatus.Active,
            Deadline = DateTime.UtcNow.AddDays(5),
            RewardTiers = new List<RewardTier> { tier }
        };

        var dto = new CreatePledgeDto
        {
            CampaignId = campaign.Id,
            RewardTierId = "tier-1",
            Amount = 300
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MakePledgeAsync(dto));
        Assert.Contains("менша за мінімальну", ex.Message);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task MakePledgeAsync_RewardTierQuantityExhausted_ThrowsInvalidOperationException()
    {
        var tier = new RewardTier
        {
            Id = "tier-limited",
            MinimumPledgeAmount = 500,
            AvailableQuantity = 0
        };

        var campaign = new Campaign
        {
            Id = "camp-1",
            Status = CampaignStatus.Active,
            Deadline = DateTime.UtcNow.AddDays(5),
            RewardTiers = new List<RewardTier> { tier }
        };

        var dto = new CreatePledgeDto
        {
            CampaignId = campaign.Id,
            RewardTierId = "tier-limited",
            Amount = 500
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _service.MakePledgeAsync(dto));
        Assert.Contains("вичерпано", ex.Message);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task MakePledgeAsync_ValidPledgeWithReward_DecreasesQuantityAndUpdatesCampaign()
    {
        var tier = new RewardTier
        {
            Id = "tier-1",
            MinimumPledgeAmount = 500,
            AvailableQuantity = 5
        };

        var campaign = new Campaign
        {
            Id = "camp-1",
            TargetAmount = 10000,
            CurrentAmount = 1000,
            Status = CampaignStatus.Active,
            Deadline = DateTime.UtcNow.AddDays(5),
            RewardTiers = new List<RewardTier> { tier }
        };

        var dto = new CreatePledgeDto
        {
            CampaignId = campaign.Id,
            RewardTierId = "tier-1",
            Amount = 600,
            BackerEmail = "backer@test.com",
            BackerPhone = "+380991234567"
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);
        _repositoryMock.Setup(r => r.UpdateAsync(campaign.Id, campaign)).Returns(Task.CompletedTask);

        var result = await _service.MakePledgeAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(600, result.Amount);
        Assert.Equal(1600, campaign.CurrentAmount);
        Assert.Equal(4, tier.AvailableQuantity);
        Assert.Single(campaign.Pledges);
        Assert.Equal(PledgeStatus.Held, campaign.Pledges[0].Status);

        _repositoryMock.Verify(r => r.UpdateAsync(campaign.Id, It.Is<Campaign>(c =>
            c.CurrentAmount == 1600 &&
            c.RewardTiers[0].AvailableQuantity == 4)), Times.Once);
    }

    [Fact]
    public async Task MakePledgeAsync_ReachingTargetAmount_ChangesStatusToFunded()
    {
        var campaign = new Campaign
        {
            Id = "camp-fund",
            TargetAmount = 1000,
            CurrentAmount = 800,
            Status = CampaignStatus.Active,
            Deadline = DateTime.UtcNow.AddDays(5)
        };

        var dto = new CreatePledgeDto
        {
            CampaignId = campaign.Id,
            Amount = 250,
            BackerEmail = "finisher@test.com"
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);
        _repositoryMock.Setup(r => r.UpdateAsync(campaign.Id, campaign)).Returns(Task.CompletedTask);

        await _service.MakePledgeAsync(dto);

        Assert.Equal(CampaignStatus.Funded, campaign.Status);
        Assert.Equal(1050, campaign.CurrentAmount);

        _repositoryMock.Verify(r => r.UpdateAsync(campaign.Id, It.Is<Campaign>(c =>
            c.Status == CampaignStatus.Funded)), Times.Once);
    }

    [Fact]
    public async Task FinalizeCampaignAsync_WhenTargetReached_SetsSuccessfulAndSettledPledges()
    {
        var pledge = new BackerPledge { Amount = 1200, Status = PledgeStatus.Held };
        var campaign = new Campaign
        {
            Id = "camp-success",
            TargetAmount = 1000,
            CurrentAmount = 1200,
            Pledges = new List<BackerPledge> { pledge }
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);
        _repositoryMock.Setup(r => r.UpdateAsync(campaign.Id, campaign)).Returns(Task.CompletedTask);

        var result = await _service.FinalizeCampaignAsync(campaign.Id);

        Assert.Equal(CampaignStatus.Successful, campaign.Status);
        Assert.Equal(PledgeStatus.Settled, campaign.Pledges[0].Status);

        _repositoryMock.Verify(r => r.UpdateAsync(campaign.Id, It.Is<Campaign>(c =>
            c.Status == CampaignStatus.Successful)), Times.Once);
    }

    [Fact]
    public async Task FinalizeCampaignAsync_WhenTargetNotReached_SetsFailedAndRefundedPledges()
    {
        var pledge = new BackerPledge { Amount = 400, Status = PledgeStatus.Held };
        var campaign = new Campaign
        {
            Id = "camp-fail",
            TargetAmount = 1000,
            CurrentAmount = 400,
            Pledges = new List<BackerPledge> { pledge }
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);
        _repositoryMock.Setup(r => r.UpdateAsync(campaign.Id, campaign)).Returns(Task.CompletedTask);

        var result = await _service.FinalizeCampaignAsync(campaign.Id);

        Assert.Equal(CampaignStatus.Failed, campaign.Status);
        Assert.Equal(PledgeStatus.Refunded, campaign.Pledges[0].Status);

        _repositoryMock.Verify(r => r.UpdateAsync(campaign.Id, It.Is<Campaign>(c =>
            c.Status == CampaignStatus.Failed)), Times.Once);
    }

    [Fact]
    public async Task FinalizeCampaignAsync_CampaignNotFound_ThrowsKeyNotFoundException()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync("ghost-id")).ReturnsAsync((Campaign?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.FinalizeCampaignAsync("ghost-id"));
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Campaign>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingCampaign_ReturnsTrueAndCallsRepositoryDelete()
    {
        var campaign = new Campaign { Id = "camp-del" };
        _repositoryMock.Setup(r => r.GetByIdAsync(campaign.Id)).ReturnsAsync(campaign);
        _repositoryMock.Setup(r => r.DeleteAsync(campaign.Id)).Returns(Task.CompletedTask);

        bool deleted = await _service.DeleteAsync(campaign.Id);

        Assert.True(deleted);
        _repositoryMock.Verify(r => r.DeleteAsync(campaign.Id), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingCampaign_ReturnsFalseAndNeverDeletes()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync("no-camp")).ReturnsAsync((Campaign?)null);

        bool deleted = await _service.DeleteAsync("no-camp");

        Assert.False(deleted);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<string>()), Times.Never);
    }
}
