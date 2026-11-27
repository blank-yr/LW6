using MyWebAPI.DTOs;

namespace MyWebAPI.Services
{
    public interface ICrowdfundingService
    {
        Task<List<CampaignResponseDto>> GetAllAsync();
        Task<CampaignResponseDto?> GetByIdAsync(string id);
        Task<CampaignResponseDto> CreateCampaignAsync(CreateCampaignDto dto, bool isVerifiedByPlatform = true);
        Task<PledgeResponseDto> MakePledgeAsync(CreatePledgeDto dto);
        Task<CampaignResponseDto> FinalizeCampaignAsync(string id);
        Task<bool> DeleteAsync(string id);
    }
}
