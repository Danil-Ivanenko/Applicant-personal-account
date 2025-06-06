using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.Data.Short;
using MyLib.DTO;
using MyLib.enums;
using System.Security.Claims;


namespace Documents.Services
{
    public interface IDocumentsService
    {
        public Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user);
        public Task<PassportDB> EntrantChangePassport(PassportChangeDTO changes, ClaimsPrincipal user);
        public Task<PassportDB> EntrantGetHisPassport(ClaimsPrincipal user);
        public Task<EducationDocumentDBShort> EntrantCreateEducationDoc(CreateEducationDocument doc, ClaimsPrincipal user, string token);
        public Task<EducationDocumentDBShort> EntrantChangeEducationDoc(ChangeEducationDocument changes, ClaimsPrincipal user, string token);
        public Task<EducationDocumentDBShort> EntrantGetHisEducationDoc(ClaimsPrincipal user);
        public  Task<EducationDocumentDBShort> ManagerGetEducationDocument(Guid userId);
        public Task<PassportDB> ManagerGetPassport(Guid userId);
        public Task<PassportDB> ManagerChangePassport(PassportChangeDTO changes, Guid entrantId, ClaimsPrincipal user, string token);
        public Task<EducationDocumentDBShort> ManagerChangeEducationDoc(ChangeEducationDocument changes, Guid entrantId, ClaimsPrincipal user, string token);
        public Task<Guid> EntrantAddFile(IFormFile uploadedFile, ScanType scanType, ClaimsPrincipal user);
        public  Task EntrantDeleteFile(ScanType scanType, ClaimsPrincipal user);
        public  Task<(byte[]? Content, string ContentType, string FileName)> EntrantGetFile(ScanType scanType, ClaimsPrincipal user);
        public Task<(byte[]? Content, string ContentType, string FileName)> GetFile(Guid fileId);
        public Task<Guid> ManagerAddFile(IFormFile uploadedFile, Guid entrantId, ScanType scanType, ClaimsPrincipal user, string token);
        public  Task ManagerDeleteFile(ScanType scanType, Guid entrantId, ClaimsPrincipal user, string token);

    }
}
