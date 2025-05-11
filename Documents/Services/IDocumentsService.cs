using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.DTO;
using MyLib.enums;
using System.Security.Claims;
using University.DTO;

namespace Documents.Services
{
    public interface IDocumentsService
    {
        public Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user);
        public Task<PassportDB> EntrantChangePassport(PassportChangeDTO changes, ClaimsPrincipal user);
        public Task<PassportDB> EntrantGetHisPassport(ClaimsPrincipal user);
        public Task<EducationDocumentDB> EntrantCreateEducationDoc(CreateEducationDocument doc, ClaimsPrincipal user);
        public Task<EducationDocumentDB> EntrantChangeEducationDoc(ChangeEducationDocument changes, ClaimsPrincipal user);
        public Task<EducationDocumentDB> EntrantGetHisEducationDoc(ClaimsPrincipal user);
        public  Task<EducationDocumentDB> ManagerGetEducationDocument(Guid userId);
        public Task<PassportDB> ManagerGetPassport(Guid userId);
        public Task<PassportDB> ManagerChangePassport(PassportChangeDTO changes, Guid entrantId);
        public Task<EducationDocumentDB> ManagerChangeEducationDoc(ChangeEducationDocument changes, Guid entrantId);
        public Task<Guid> EntrantAddFile(IFormFile uploadedFile, ScanType scanType, ClaimsPrincipal user);
        public  Task EntrantDeleteFile(ScanType scanType, ClaimsPrincipal user);
        public  Task<(byte[]? Content, string ContentType, string FileName)> EntrantGetFile(ScanType scanType, ClaimsPrincipal user);
        public Task<(byte[]? Content, string ContentType, string FileName)> GetFile(Guid fileId);
        public Task<Guid> Test();
    }
}
