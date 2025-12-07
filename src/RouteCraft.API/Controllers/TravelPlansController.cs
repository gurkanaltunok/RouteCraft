using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RouteCraft.Application.DTOs.TravelPlan;
using RouteCraft.API.Services;
using RouteCraft.Domain.Entities;
using System.Security.Claims;

namespace RouteCraft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TravelPlansController : ControllerBase
{
    private readonly ITravelPlanService _travelPlanService;
    private readonly ILogger<TravelPlansController> _logger;
    private readonly UserManager<AppUser> _userManager;

    public TravelPlansController(ITravelPlanService travelPlanService, ILogger<TravelPlansController> logger, UserManager<AppUser> userManager)
    {
        _travelPlanService = travelPlanService;
        _logger = logger;
        _userManager = userManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<TravelPlanDto>>> GetAll()
    {
        try
        {
            var travelPlans = await _travelPlanService.GetAllAsync();
            return Ok(travelPlans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan listesi alınırken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TravelPlanDto>> GetById(int id)
    {
        try
        {
            var travelPlan = await _travelPlanService.GetByIdAsync(id);
            if (travelPlan == null)
            {
                return NotFound(new { message = "Rota planı bulunamadı." });
            }

            return Ok(travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan alınırken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<TravelPlanDto>> Create([FromBody] CreateTravelPlanRequest request)
    {
        try
        {
            // Kullanıcı giriş yapmışsa onun ID'sini kullan, yoksa anonymous kullanıcı ID'sini bul
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            
            if (string.IsNullOrEmpty(userId))
            {
                // Anonymous kullanıcı ID'sini bul
                var anonymousUser = await _userManager.FindByNameAsync("anonymous");
                if (anonymousUser == null)
                {
                    return BadRequest(new { message = "Sistem hatası: Anonymous kullanıcı bulunamadı." });
                }
                userId = anonymousUser.Id;
            }

            var travelPlan = await _travelPlanService.CreateAsync(request, userId);
            return CreatedAtAction(nameof(GetById), new { id = travelPlan.TravelPlanID }, travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan oluşturulurken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TravelPlanDto>> Update(int id, [FromBody] CreateTravelPlanRequest request)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Kullanıcı kimliği bulunamadı." });
            }

            var travelPlan = await _travelPlanService.UpdateAsync(id, request, userId);
            if (travelPlan == null)
            {
                return NotFound(new { message = "Rota planı bulunamadı veya düzenleme yetkiniz yok." });
            }

            return Ok(travelPlan);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan güncellenirken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "Kullanıcı kimliği bulunamadı." });
            }

            var result = await _travelPlanService.DeleteAsync(id, userId);
            if (!result)
            {
                return NotFound(new { message = "Rota planı bulunamadı veya silme yetkiniz yok." });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Travel plan silinirken hata oluştu.");
            return StatusCode(500, new { message = "Bir hata oluştu." });
        }
    }
}


