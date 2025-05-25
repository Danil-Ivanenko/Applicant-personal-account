
using MyLib.Data;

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
        public Task TestSendMessage(string toEmail, string bodyText);
    }
}
