using General.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.enums;
using MyLib.Extensions;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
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
    [Authorize]
    [HttpGet("getEdDocType/{id}")]
    public async Task<IActionResult> getEdDocType([FromRoute] Guid id)
    {
        return Ok(await _generalService.getEdDocType(id));
    }
    [Authorize]
    [HttpGet("check-EdDocType/{id}")]
    public async Task<IActionResult> checkEdDocType([FromRoute] Guid id)
    {
        return Ok(await _generalService.checkEdDocType(id));
    }
    [Authorize]
    [HttpGet("check-faculty/{id}")]
    public async Task<IActionResult> checkFaculty([FromRoute] Guid id)
    {
        return Ok(await _generalService.checkFaculty(id));
    }

    [HttpGet("check-manager-entrant-pair/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> checkManagerEntrantPair([FromRoute] Guid id)
    {
        return Ok(await _generalService.amIManagerOfStudent(id, User));
    }


    [HttpPost("entrant-add-program/{id}")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> entrantAddProgram([FromRoute] Guid id)
    {
        return Ok(await _generalService.addProgram(id,User, HttpContext.getToken()));
    }


    [HttpPost("test-rabbitMq")]//? тестовая
    public async Task<IActionResult> testrabbitMq()
    {
        await _generalService.TestSendMessage();
        return Ok();
    }
   
    [HttpDelete("delete-manager-mentoin/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> deleteManager([FromRoute] Guid id)
    {
        await _generalService.DeleteManagerMention(id);
        return Ok();
    }
    [HttpGet("get-programs")]
    [Authorize]
    public async Task<IActionResult> getPrograms([FromQuery] Guid? facultyId,
                [FromQuery]  int? educationLevelId,
                [FromQuery] string? educationForm,
                [FromQuery] string? language,
                [FromQuery] string? code,
                [FromQuery] [Range(1, int.MaxValue)] int page=1,
                [FromQuery][Range(1, int.MaxValue)] int pageSize=10)
    {
        return Ok(await _generalService.getPrograms(facultyId, educationLevelId, educationForm,language, code, page, pageSize));
    }

    [HttpPut("entrant-change-program-priority/{id}")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantChangeProgramPriority([FromRoute] Guid id, [FromQuery][Range(1, int.MaxValue)] int newPriority)
    {
        return Ok(await _generalService.entrantChangeProgramPriority(id, newPriority, User));
    }

    [HttpDelete("entrant-delete-program/{id}")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantDeleteProgramPriority([FromRoute] Guid id)
    {
        return Ok(await _generalService.entrantDeleteProgram(id, User));
    }

    [HttpPut("manager-take-entance/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ManagerTakeEntrance([FromRoute] Guid id)
    {
        return Ok(await _generalService.managerTakeEntrance(id, User, HttpContext.getToken()));
    }

    [HttpGet("manager-get-entant-programs/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> GetEntrantPrograms([FromRoute] Guid id)
    {
        return Ok(await _generalService.getEntrantPrograms(id));
    }

    [HttpDelete("manager-reject-entrance/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> RejectEntrance([FromRoute] Guid id)
    {
        await _generalService.managerRejectEntrance(id, User);
        return Ok();
    }
    
    [HttpPut("manager-change-entrance-status/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ChangeEntanceStatus([FromRoute] Guid id, EntranceStatus newEntranceStatus)
    {
        return Ok(await _generalService.managerChangeEntranceStatus(id, newEntranceStatus, User));
    }

    [HttpGet("manager-get-entrance-Requests")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> GetRequests(
            [FromQuery] Guid? educationProgramId,
            [FromQuery] List<Guid>? facultyIds,
            [FromQuery] EntranceStatus? entranceStatus,
            [FromQuery] bool? hasNoManager,
            [FromQuery] bool? iAmManager,
            [FromQuery][Range(1, int.MaxValue)] int page =1,
            [FromQuery][Range(1, int.MaxValue)] int pageSize=10)
    {
        return Ok(await _generalService.getEntranceRequests(User,educationProgramId,facultyIds,entranceStatus,hasNoManager,iAmManager,page,pageSize));
    }
    [HttpGet("get-faculties")]
    [Authorize]
    public async Task<IActionResult> getFaculties()
    {
        return Ok(await _generalService.getFaculties());
    }

    [HttpGet("get-import-statuses")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> getImportStatuses()
    {
        return Ok( await _generalService.getImportStatuses());
    }

    [HttpPost("add-education-levels")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> addEdLevels()
    {
        await _generalService.postEducationLevels();
        return Ok();
    }

    [HttpPost("add-doc-types")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> addDocTypes()
    {
        await _generalService.postDocTypes();
        return Ok();
    }

    [HttpPost("add-faculties")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> addFaculties()
    {
        await _generalService.postFaculties();
            
        return Ok();
    }


    [HttpPost("add-programs")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> addPrograms()
    {
        await _generalService.postPrograms();
        return Ok();
    }
}
