using AutoMapper;
using MyWebAPI.DTOs;
using MyWebAPI.Models;

namespace MyWebAPI.Mapping;

public class CrowdfundingProfile : Profile
{
    public CrowdfundingProfile()
    {
        CreateMap<Campaign, CampaignResponseDto>();
        CreateMap<RewardTier, RewardTierResponseDto>();
        CreateMap<BackerPledge, PledgeResponseDto>();
        CreateMap<CreateRewardTierDto, RewardTier>();
    }
}
