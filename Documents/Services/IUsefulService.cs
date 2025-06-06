using MyLib.Data;
using MyLib.Data.Short;
using MyLib.DTO;
using System.Security.Claims;

namespace Documents.Services
{

    public interface IUsefulService
    {
        //public string GetUserIdFromClaimsPrincipal(ClaimsPrincipal user);
        public Task<bool> CheckPassportIfExisted(Guid userId);
        public Task<bool> CheckEducationDocIfExisted(Guid userId);
        public Task validEdDocType(Guid id, string? token   );
        public Task<PassportDB> GetPassportByUserId(Guid userId);
        public Task<EducationDocumentDBShort> GetEducationDocByUserId(Guid userId);
        //public Task<EducationDocumentTypeModel> GetEducationDocType(Guid id);
        public Task<(byte[]? Content, string ContentType, string FileName)> GetFileToAPI(Guid? fileId);
        public Task DeleteFile(Guid? fileId);
        public bool IsValidImageHeader(IFormFile file);
        public bool StartsWith(byte[] buffer, byte[] header);
        public string GetContentTypeFromFileName(string fileName);
        public Task CheckManagerStudentPair(Guid id, string? token);
    }
}
