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
    [HttpPost("FIle")]
    public async Task<IActionResult> CreatFile(IFormFile uploadedFile)
    {
        await _documentsService.AddFile(uploadedFile);
        return Ok();
    }

    [HttpGet("FIle1")]
    public async Task<IActionResult> Crea1tFile(Guid id)
    {
        //var (content, contentType, fileName) = await _documentsService.Ge1tFile(id);

        //return File(content, contentType, fileName); -- ссылка на файл
        //return File(content, contentType); -- файл
        var (content, contentType, fileName) = await _documentsService.Ge1tFile(id);

        return File(content, contentType);
    }
}
