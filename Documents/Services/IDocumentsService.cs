using MyLib.Data;
using MyLib.DTO;
using System.Security.Claims;
using University.DTO;

namespace Documents.Services
{
    public interface IDocumentsService
    {
        public Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user);
    }
}
