
using MyLib.Data;
using MyLib.DTO;

namespace General.Services
{
    public interface IUsefulGeneralService
    {
        public Task<EducationProgramModel> getProgram(Guid id);
        public Task<EducationDocumentTypeModel> getEdDocTypeById(Guid id);
        public Task<bool> checkEdDocIfExist(Guid id);
        public Task<bool> checkFacultyIfExist(Guid id);
        public Task<List<EntrantEducationProgram>> getEntrantEducationPrograms(Guid entrantId);
        public Task<Guid?> getEdDocId(string? token);
        public Task<EntrantEducationProgram> getEntrantEducationProgramByProgramAndEntrantId(Guid programId, Guid entrantId);
        public Task<EntrantEducationProgram> getEntrantEducationProgramById(Guid programId);
        public Task SendMessage(string toEmail, string bodyText);
        public  Task<string> GetEntrantName(Guid id, string? token);
        public Task<List<EducationLevelDTO>> getEducationLevelsFromDic();
        public Task<List<EducationDocumentTypeModelDTO>> getDocTypesFromDic();
        public Task<List<FacultyModel>> getFacultiesFromDic();
        public Task<ProgramPagedListModel> getProgramsFromDic();
        public Task<Guid?> getManagerFaculyId(string? token);
        public Task<ManagerProfileDTO> getManagerById(Guid id, string? token);
    }
}
