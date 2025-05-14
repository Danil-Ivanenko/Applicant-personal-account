using University.Data;

namespace Auth.Services
{
    public interface IUsefulAuthService
    {
        public Task CheckEmailIfUsed(string email);
        public Task<Guid?> getPassportId(Guid? userId, string? token);
        public Task<Guid?> getEdDocId(Guid? userId, string? token);
        public Task<EntrantDB> getEntrantById(Guid id);
        public Task<ManagerProfileDB> getManagerProfile(Guid id);
    }
}
