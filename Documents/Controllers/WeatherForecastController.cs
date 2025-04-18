using Documents.Services;
using Microsoft.AspNetCore.Mvc;
using MyLib.DTO;

namespace Documents.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly IDocumentsService _documentsService;

    public WeatherForecastController(IDocumentsService documentsService)
    {
        _documentsService = documentsService;
    }
    [HttpPost("login1")]
    public async Task<IActionResult> Get(CreatePassportDTO passport)
    {
        return Ok(await _documentsService.EntrantCreatePassport(passport, User));
    }
}
