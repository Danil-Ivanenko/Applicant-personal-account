using Documents.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyLib.DTO;
using MyLib.enums;
using System.Security.Claims;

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
    public async Task<IActionResult> EntrantCreatePassport(CreatePassportDTO passport)
    {
        return Ok(await _documentsService.EntrantCreatePassport(passport, User));
    }
    [HttpPut("entrant-change-passport")]
    public async Task<IActionResult> EntrantChangePassport(PassportChangeDTO changes)
    {
        return Ok(await _documentsService.EntrantChangePassport(changes, User));
    }

    [HttpGet("entrant-get-passport")]
    public async Task<IActionResult> EntrantGetHisPassport()
    {
        return Ok(await _documentsService.EntrantGetHisPassport( User));
    }
    [HttpPost("entrant-create-education-doc")]
    public async Task<IActionResult> EntrantCreateEducationDoc(CreateEducationDocument doc)
    {
        return Ok(await _documentsService.EntrantCreateEducationDoc(doc, User));
    }
    [HttpPut("entrant-change-education-doc")]
    public async Task<IActionResult> EntrantChangeEducationDoc(ChangeEducationDocument changes)
    {
        return Ok(await _documentsService.EntrantChangeEducationDoc(changes, User));
    }
    [HttpGet("entrant-get-education-doc")]
    public async Task<IActionResult> EntrantGetHisEducationDoc()
    {
        return Ok(await _documentsService.EntrantGetHisEducationDoc(User));
    }

    [HttpGet("manager-get-education-doc/{id}")]
    public async Task<IActionResult> ManagerGetEducationDocument([FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerGetEducationDocument(id));
    }

    [HttpGet("manager-get-passport/{id}")]
    public async Task<IActionResult> ManagerGetPassport([FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerGetPassport(id));
    }

    [HttpPut("manager-change-passport/{id}")]
    public async Task<IActionResult> EntrantChangePassport(PassportChangeDTO changes, [FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerChangePassport(changes, id));
    }

    [HttpPut("manager-change-education-doc/{id}")]
    public async Task<IActionResult> ManagerChangeEducationDoc(ChangeEducationDocument changes, [FromRoute] Guid id)
    {
        return Ok(await _documentsService.ManagerChangeEducationDoc(changes, id));
    }

    [HttpPost("entrant-add-file")]
    public async Task<IActionResult> EntrantAddFile(IFormFile uploadedFile, ScanType scanType)
    {
        return Ok(await _documentsService.EntrantAddFile(uploadedFile, scanType, User));
    }
    [HttpDelete("entrant-delete-file")]
    public async Task<IActionResult> EntrantDeleteFile(ScanType scanType)
    {
        await _documentsService.EntrantDeleteFile(scanType, User);
        return Ok();
    }

    [HttpGet("entrant-get-file")]
    public async Task<IActionResult> EntrantGetFile(ScanType scanType)
    {
        return Ok(await _documentsService.EntrantGetFile(scanType, User));
    }

    [HttpGet("manager-get-file/{id}")]
    public async Task<IActionResult> GetFile(Guid id)
    {
        return Ok(await _documentsService.GetFile(id));
    }
    [Authorize(Roles = "Entrant")]
    [HttpGet("test")]
    public async Task<IActionResult> sdadsad()
    {
        return Ok(await _documentsService.Test());
    }
    //var (content, contentType, fileName) = await _documentsService.Ge1tFile(id);
    //return File(content, contentType, fileName); -- ссылка на файл
    //return File(content, contentType); -- файл
}
