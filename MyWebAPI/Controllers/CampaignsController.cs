using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWebAPI.DTOs;
using MyWebAPI.Services;

namespace MyWebAPI.Controllers;

[ApiController]
[Route("api/campaigns")]
[Tags("campaigns")]
[Authorize]
public class CampaignsController : ControllerBase
{
    private readonly ICrowdfundingService _service;

    public CampaignsController(ICrowdfundingService service)
    {
        _service = service;
    }

    // GET /api/campaigns — отримати всі кампанії
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CampaignResponseDto>>> GetAll()
    {
        var list = await _service.GetAllAsync();
        return Ok(list);
    }

    // GET /api/campaigns/{id} — отримати кампанію за ID
    [HttpGet("{id}")]
    public async Task<ActionResult<CampaignResponseDto>> GetById([FromRoute] string id)
    {
        var campaign = await _service.GetByIdAsync(id);
        if (campaign == null)
            return NotFound($"Кампанію з ID={id} не знайдено.");

        return Ok(campaign);
    }

    // POST /api/campaigns — створити нову кампанію
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CampaignResponseDto>> Create([FromBody] CreateCampaignDto dto)
    {
        var campaign = await _service.CreateCampaignAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = campaign.Id }, campaign);
    }

    // POST /api/campaigns/pledge — внести підтримку/заставу
    [HttpPost("pledge")]
    public async Task<ActionResult<PledgeResponseDto>> MakePledge([FromBody] CreatePledgeDto dto)
    {
        try
        {
            var pledge = await _service.MakePledgeAsync(dto);
            return Ok(pledge);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message); // 404
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message); // 409
        }
    }

    // POST /api/campaigns/{id}/finalize — підбиття підсумків (All-or-Nothing)
    [HttpPost("{id}/finalize")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CampaignResponseDto>> Finalize([FromRoute] string id)
    {
        try
        {
            var campaign = await _service.FinalizeCampaignAsync(id);
            return Ok(campaign);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message); // 404
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message); // 409
        }
    }

    // DELETE /api/campaigns/{id} — видалити кампанію
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
            return NotFound($"Кампанію з ID={id} не знайдено.");

        return NoContent();
    }
}
