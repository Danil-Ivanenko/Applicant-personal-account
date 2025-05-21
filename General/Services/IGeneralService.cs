using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.DTO;
using System.Security.Claims;

namespace General.Services
{
    public interface IGeneralService
    {
        public Task<ProgramPagedListModel> getPrograms(
                Guid? facultyId,
                int? educationLevelId,
                string? educationForm,
                string? language,
                string? code,
                int page,
                int pageSize 
            );
        public Task<List<EntrantEducationProgram>> addProgram(Guid id, ClaimsPrincipal user, string token);
        public Task<EducationDocumentTypeModel> getEdDocType(Guid id);
        public Task<bool> checkEdDocType(Guid id);
        public Task AddDocTypes(EducationDocumentTypeModel add);
        public Task<List<EntrantEducationProgram>> entrantChangeProgramPriority(Guid id, int newPriority, ClaimsPrincipal user);
        public Task<List<EntrantEducationProgram>> entrantDeleteProgram(Guid id, ClaimsPrincipal user);
        public Task TestSendMessage();
    }
}
