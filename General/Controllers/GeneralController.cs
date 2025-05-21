using General.Services;
using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.Extensions;
namespace General.Controllers;

[ApiController]
[Route("[controller]")]
public class GeneralController : ControllerBase
{
    private readonly IGeneralService _generalService;
    public GeneralController(IGeneralService generalService)
    {
        _generalService = generalService;
    }

    [HttpGet("getEdDocType/{id}")]
    public async Task<IActionResult> getEdDocType([FromRoute] Guid id)
    {
        return Ok(await _generalService.getEdDocType(id));
    }

    [HttpGet("check-EdDocType/{id}")]
    public async Task<IActionResult> checkEdDocType([FromRoute] Guid id)
    {
        return Ok(await _generalService.checkEdDocType(id));
    }
    [HttpPut("entrant-add-program/{id}")]
    public async Task<IActionResult> entrantAddProgram([FromRoute] Guid id)
    {
        return Ok(await _generalService.addProgram(id,User, HttpContext.getToken()));
    }

    [HttpPost("entrant-add-doc-types")]//? тестовая
    public async Task<IActionResult> AddProgram(EducationDocumentTypeModel add)
    {
        await _generalService.AddDocTypes(add);
        return Ok();
    }

    [HttpPost("test-rabbitMq")]//? тестовая
    public async Task<IActionResult> testrabbitMq()
    {
        await _generalService.TestSendMessage();
        return Ok();
    }
}
