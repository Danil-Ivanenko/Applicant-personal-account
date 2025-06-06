using Documents.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyLib.DTO;
using MyLib.enums;
using System.Security.Claims;
using MyLib.Extensions;
using System.ComponentModel.DataAnnotations;
namespace Documents.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentsService _documentsService;

    public DocumentsController(IDocumentsService documentsService)
    {
        _documentsService = documentsService;
    }
    
    [HttpPost("entrant-create-passport")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantCreatePassport(CreatePassportDTO passport)
    {
        return Ok(await _documentsService.EntrantCreatePassport(passport, User));
    }
   
    [HttpPut("entrant-change-passport")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantChangePassport(PassportChangeDTO changes)
    {
        return Ok(await _documentsService.EntrantChangePassport(changes, User));
    }

    [HttpGet("entrant-get-passport")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantGetHisPassport()
    {
        return Ok(await _documentsService.EntrantGetHisPassport( User));
    }
    [HttpPost("entrant-create-education-doc")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantCreateEducationDoc(CreateEducationDocument doc)
    {
        return Ok(await _documentsService.EntrantCreateEducationDoc(doc, User, HttpContext.getToken()));
    }
    [HttpPut("entrant-change-education-doc")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantChangeEducationDoc(ChangeEducationDocument changes)
    {
        return Ok(await _documentsService.EntrantChangeEducationDoc(changes, User, HttpContext.getToken()));
    }
    [HttpGet("entrant-get-education-doc")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantGetHisEducationDoc()
    {
        return Ok(await _documentsService.EntrantGetHisEducationDoc(User));
    }

    [HttpGet("manager-get-education-doc/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ManagerGetEducationDocument([FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerGetEducationDocument(id));
    }

    [HttpGet("manager-get-passport/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ManagerGetPassport([FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerGetPassport(id));
    }

    [HttpPut("manager-change-passport/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")] 
    public async Task<IActionResult> EntrantChangePassport(PassportChangeDTO changes, [FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerChangePassport(changes, id,User, HttpContext.getToken()));
    }

    [HttpPut("manager-change-education-doc/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ManagerChangeEducationDoc(ChangeEducationDocument changes, [FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerChangeEducationDoc(changes, id, User, HttpContext.getToken()));
    }

    [HttpPost("entrant-add-file")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantAddFile(IFormFile uploadedFile,[Required] ScanType scanType)
    {
        return Ok(await _documentsService.EntrantAddFile(uploadedFile, scanType, User));
    }
    [HttpDelete("entrant-delete-file")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantDeleteFile([Required] ScanType scanType)
    {
        await _documentsService.EntrantDeleteFile(scanType, User);
        return Ok();
    }

    [HttpPost("manager-add-file/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ManagerAddFile(IFormFile uploadedFile, [FromRoute] Guid id, [Required] ScanType scanType)
    {
        return Ok(await _documentsService.ManagerAddFile(uploadedFile,id, scanType, User, HttpContext.getToken()));
    }

    [HttpDelete("manager-delete-file{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> ManagerDeleteFile([Required] ScanType scanType, [FromRoute] Guid id)
    {
        await _documentsService.ManagerDeleteFile(scanType, id, User, HttpContext.getToken());
        return Ok();
    }




    [HttpGet("entrant-get-file")]
    [Authorize(Roles = "Entrant")]
    public async Task<IActionResult> EntrantGetFile([Required] ScanType scanType, [Required] returnedFile returnedFile)
    {
        var (content, contentType, fileName) = await _documentsService.EntrantGetFile(scanType, User);
        if (returnedFile == returnedFile.download)
        {
            return (File(content, contentType, fileName));
        }
        else
        {
            return (File(content, contentType));
        }
    }

    [HttpGet("manager-get-file/{id}")]
    [Authorize(Roles = "Manager,MainManager,Admin")]
    public async Task<IActionResult> GetFile([Required] Guid id, [Required] returnedFile returnedFile)
    {
        var (content, contentType, fileName) = await _documentsService.GetFile(id);
        if (returnedFile == returnedFile.download)
        {
            return (File(content, contentType, fileName) );
        }
        else
        {
            return (File(content, contentType));
        }

    }

    
    //var (content, contentType, fileName) = await _documentsService.Ge1tFile(id);
    //return File(content, contentType, fileName); -- ссылка на файл
    //return File(content, contentType); -- файл
}
