using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.DTO;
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
        //public Task<PassportDB> ManagerChangePassport(PassportChangeDTO changes, Guid entrantId);
        //public Task<EducationDocumentDB> ManagerChangeEducationDoc(ChangeEducationDocument changes, Guid entrantId);
        public Task<Guid> AddFile(IFormFile uploadedFile);
        public Task<(byte[]? Content, string ContentType, string FileName)> Ge1tFile(Guid fileId);
    }
}
