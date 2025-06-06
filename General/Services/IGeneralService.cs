using Microsoft.AspNetCore.Mvc;
using MyLib.Data;
using MyLib.DTO;
using MyLib.enums;
using System.ComponentModel.DataAnnotations;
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
                [Range(1, int.MaxValue)] int page,
                [Range(1, int.MaxValue)] int pageSize 
            );
        public Task<List<EntrantEducationProgram>> addProgram(Guid id, ClaimsPrincipal user, string token);
        public Task<EducationDocumentTypeModel> getEdDocType(Guid id);
        public Task<bool> checkEdDocType(Guid id);
        public Task<bool> checkFaculty(Guid id);
        public Task<List<EducationDocumentTypeModel>> getDocTypes();
        public Task<List<EntrantEducationProgram>> entrantGetHisPrograms(ClaimsPrincipal user);
        public Task<List<EntrantEducationProgram>> ManagerChangeProgramPriority(Guid id, int newPriority, ClaimsPrincipal user);
        public Task<List<EntrantEducationProgram>> ManagerDeleteProgram(Guid id, ClaimsPrincipal user);
        public Task<List<EntrantEducationProgram>> entrantChangeProgramPriority(Guid id, [Range(1, int.MaxValue)] int newPriority, ClaimsPrincipal user);
        public Task<List<EntrantEducationProgram>> entrantDeleteProgram(Guid id, ClaimsPrincipal user);
        public Task<EntrantEducationProgram> managerTakeEntrance(Guid programId, ClaimsPrincipal user, string token);
        public Task<List<EntrantEducationProgram>> getEntrantPrograms(Guid entrantId);
        public Task<EntrantEducationProgram> managerRejectEntrance(Guid programId, ClaimsPrincipal user);
        public Task<EntrantEducationProgram> managerChangeEntranceStatus(Guid programId, EntranceStatus newEntranceStatus, ClaimsPrincipal user, string token);
        public Task<EntrancePagedListModel> getEntranceRequests(
            ClaimsPrincipal user,
            Guid? educationProgramId,
            List<Guid>? facultyIds,
            EntranceStatus? entranceStatus,
            bool? hasNoManager,
            bool? iAmManager,
            [Range(1, int.MaxValue)] int page ,
            [Range(1, int.MaxValue)] int pageSize);
        public Task DeleteManagerMention(Guid id);
        public Task<bool> amIManagerOfStudent(Guid id, ClaimsPrincipal user);
        public  Task<EntrantEducationProgram> mainManagerAppointToEntrance(Guid managerId, Guid programId, string token);
        public Task<ImportStatusDTO> getImportStatuses();

        public Task<List<FacultyModel>> getFaculties();
        public Task TestSendMessage();
        public Task postEducationLevels();
        public Task postDocTypes();
        public Task postFaculties();
        public Task postPrograms();

    }
}
