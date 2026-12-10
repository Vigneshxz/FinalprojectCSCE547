
using Microsoft.AspNetCore.Mvc;
using MinorProject5.Business.Services;
using MinorProject5.Data.Models;

namespace MinorProject5.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly SettingService _service;

    public SettingsController(SettingService service)
    {
        _service = service;
    }

    // GET ALL SETTINGS
    [HttpGet]
    public async Task<ActionResult<List<Setting>>> GetAll()
    {
        var settings = await _service.GetAllAsync();
        return Ok(settings);
    }

    // GET ONE SETTING
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Setting>> GetById(int id)
    {
        try
        {
            var setting = await _service.GetByIdAsync(id);

            if (setting == null)
                return NotFound();

            return Ok(setting);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
