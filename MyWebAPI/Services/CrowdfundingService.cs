using AutoMapper;
using MyWebAPI.DTOs;
using MyWebAPI.Enums;
using MyWebAPI.Models;
using MyWebAPI.Repositories;

namespace MyWebAPI.Services;

public class CrowdfundingService : ICrowdfundingService
{
    private readonly IRepository<Campaign> _repository;
    private readonly IMapper _mapper;

    public CrowdfundingService(IRepository<Campaign> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CampaignResponseDto>> GetAllAsync()
    {
        var campaigns = await _repository.GetAllAsync();
        return _mapper.Map<List<CampaignResponseDto>>(campaigns);
    }

    public async Task<CampaignResponseDto?> GetByIdAsync(string id)
    {
        var campaign = await _repository.GetByIdAsync(id);
        return campaign == null ? null : _mapper.Map<CampaignResponseDto>(campaign);
    }

    // Бізнес-задача 1: Заявка на запуск та модерація
    public async Task<CampaignResponseDto> CreateCampaignAsync(CreateCampaignDto dto, bool isVerifiedByPlatform = true)
    {
        var campaign = new Campaign
        {
            Title = dto.Title,
            Description = dto.Description,
            AuthorIban = dto.AuthorIban,
            TargetAmount = dto.TargetAmount,
            CurrentAmount = 0,
            CreatedAt = DateTime.UtcNow,
            Deadline = DateTime.UtcNow.AddDays(dto.DurationDays),
            Status = isVerifiedByPlatform ? CampaignStatus.Active : CampaignStatus.PendingModeration,
            RewardTiers = dto.RewardTiers.Select(rt => _mapper.Map<RewardTier>(rt)).ToList()
        };

        await _repository.CreateAsync(campaign);
        return _mapper.Map<CampaignResponseDto>(campaign);
    }

    // Бізнес-задача 2: Оформлення внеску та бронювання винагороди
    public async Task<PledgeResponseDto> MakePledgeAsync(CreatePledgeDto dto)
    {
        var campaign = await _repository.GetByIdAsync(dto.CampaignId)
            ?? throw new KeyNotFoundException($"Кампанію з ID={dto.CampaignId} не знайдено.");

        if (campaign.Status != CampaignStatus.Active && campaign.Status != CampaignStatus.Funded)
            throw new InvalidOperationException("Внесок можливий лише для активної кампанії.");

        if (DateTime.UtcNow > campaign.Deadline)
            throw new InvalidOperationException("Термін збору коштів вичерпано.");

        if (!string.IsNullOrEmpty(dto.RewardTierId))
        {
            var tier = campaign.RewardTiers.FirstOrDefault(t => t.Id == dto.RewardTierId)
                ?? throw new KeyNotFoundException("Обраний рівень винагороди не знайдено.");

            if (dto.Amount < tier.MinimumPledgeAmount)
                throw new InvalidOperationException($"Сума внеску менша за мінімальну для цієї винагороди ({tier.MinimumPledgeAmount} грн).");

            if (tier.AvailableQuantity.HasValue)
            {
                if (tier.AvailableQuantity.Value <= 0)
                    throw new InvalidOperationException("Доступну кількість цієї винагороди вичерпано.");
                tier.AvailableQuantity--;
            }
        }

        var pledge = new BackerPledge
        {
            CampaignId = campaign.Id,
            RewardTierId = dto.RewardTierId,
            BackerEmail = dto.BackerEmail,
            BackerPhone = dto.BackerPhone,
            Amount = dto.Amount,
            Status = PledgeStatus.Held
        };

        campaign.Pledges.Add(pledge);
        campaign.CurrentAmount += dto.Amount;

        if (campaign.CurrentAmount >= campaign.TargetAmount && campaign.Status == CampaignStatus.Active)
        {
            campaign.Status = CampaignStatus.Funded;
        }

        await _repository.UpdateAsync(campaign.Id, campaign);
        return _mapper.Map<PledgeResponseDto>(pledge);
    }

    // Бізнес-задача 3: Закриття збору за правилом All-or-Nothing
    public async Task<CampaignResponseDto> FinalizeCampaignAsync(string id)
    {
        var campaign = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Кампанію з ID={id} не знайдено.");

        if (campaign.CurrentAmount >= campaign.TargetAmount)
        {
            campaign.Status = CampaignStatus.Successful;
            foreach (var pledge in campaign.Pledges)
            {
                pledge.Status = PledgeStatus.Settled;
            }
        }
        else
        {
            campaign.Status = CampaignStatus.Failed;
            foreach (var pledge in campaign.Pledges)
            {
                pledge.Status = PledgeStatus.Refunded;
            }
        }

        await _repository.UpdateAsync(campaign.Id, campaign);
        return _mapper.Map<CampaignResponseDto>(campaign);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var campaign = await _repository.GetByIdAsync(id);
        if (campaign == null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
