using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


using MyLib.DTO;
using MyLib.Extensions;
using MyLib.UniversalUsefulService;
using System.Text.Json;
using System.Net.Http.Headers;
using MyLib.Data;
using static System.Net.WebRequestMethods;
using Auth.Services;
using MyLib.Exceptions;
using MyLib.Constants;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using MyLib;

namespace University.Services.ServisesImplementations
{
    public class UserServiceImpl : IUserService
    {

        private readonly DataContext _context;
        private readonly IHasherService _hasherService;
        private readonly ITokenService _tokenService;
        private readonly HttpClient _httpClient;
        private readonly IUsefulAuthService _usefulAuthService;

        public UserServiceImpl(DataContext context, IHasherService hasherService, ITokenService tokenService, HttpClient httpClient, IUsefulAuthService usefulAuthService)
        {
            _context = context;
            _hasherService = hasherService;
            _tokenService = tokenService;
            _httpClient = httpClient;
            _usefulAuthService = usefulAuthService;
        }

        public async Task<TokenResponseDTO> LoginUser(UserLoginDTO user)
        {
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Email == user.Email);
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Email == user.Email);

            if (foundEntrant != null && _hasherService.CheckPassword(foundEntrant.Password, user.Password))
            {
                List<string> roles = new List<string>();
                roles.Add("Entrant");
                string token = _tokenService.CreateAccessTokenById(foundEntrant.Id, roles);
                var refreshToken = new RefreshTokenDB
                {
                    Id = Guid.NewGuid(),
                    UserID = foundEntrant.Id,
                    Token = _tokenService.GenerateRefreshToken(),
                };
                await _tokenService.HandleTokens(foundEntrant.Id, refreshToken.Id);

                _context.RefreshTokens.Add(refreshToken);
                await _context.SaveChangesAsync();

                return new TokenResponseDTO
                {
                    AccessToken = token,
                    RefreshToken = refreshToken.Token,
                };
            }
            else if (foundManager != null && _hasherService.CheckPassword(foundManager.Password, user.Password))
            {
                List<string> roles = new List<string>();
                roles.Add("Manager");
                if( foundManager.IsMain == true)
                {
                    roles.Add("MainManager");
                }
                if (await _context.Admins.FirstOrDefaultAsync(m => m.Id == foundManager.Id) != null)
                {
                    roles.Add("Admin");
                }
                string token = _tokenService.CreateAccessTokenById(foundManager.Id, roles);
                var refreshToken = new RefreshTokenDB
                {
                    Id = Guid.NewGuid(),
                    UserID = foundManager.Id,
                    Token = _tokenService.GenerateRefreshToken(),
                };
                await _tokenService.HandleTokens(foundManager.Id, refreshToken.Id);

                _context.RefreshTokens.Add(refreshToken);
                await _context.SaveChangesAsync();

                return new TokenResponseDTO
                {
                    AccessToken = token,
                    RefreshToken = refreshToken.Token,
                };
            }
            
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
            
        }

        public async Task<TokenResponseDTO> RegisterEntrant(EntrantRegisterDTO user)
        {
            await _usefulAuthService.CheckEmailIfUsed(user.Email);
            EntrantDB newEntrant = new EntrantDB
            {
                Id = Guid.NewGuid(),
                Name = user.Name,
                Email = user.Email,
                Password = _hasherService.HashPassword(user.Password),
                BirthDate = user.BirthDate,
                Gender = user.Gender,
                Citizenship = user.Citizenship,
                PhoneNumber = user.PhoneNumber

            };
            _context.Entrants.Add(newEntrant);
            
            var refreshToken = new RefreshTokenDB
            {
                Id = Guid.NewGuid(),
                UserID = newEntrant.Id,
                Token = _tokenService.GenerateRefreshToken(),
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();

            List<string> roles = new List<string>();
            roles.Add("Entrant");

            string token = _tokenService.CreateAccessTokenById(newEntrant.Id, roles);

            return new TokenResponseDTO
            {
                AccessToken = token,
                RefreshToken = refreshToken.Token,
            };
        }
        public async Task<TokenResponseDTO> RefreshToken(RefreshTokenDTO token)
        {
            var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == token.RefreshToken);

            if (refreshToken == null)
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.REFRESH_TOKEN_IS_NOT_VALID);

            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == refreshToken.UserID);
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Id == refreshToken.UserID);
            List<string> roles = new List<string>();
            if (foundEntrant != null )
            {
                roles.Add("Entrant");
            }
            else if (foundManager != null)
            {
                roles.Add("Manager");
                if (foundManager.IsMain == true)
                {
                    roles.Add("MainManager");
                }
                if (await _context.Admins.FirstOrDefaultAsync(m => m.Id == foundManager.Id) != null)
                {
                    roles.Add("Admin");
                }
            }



            string accessToken = _tokenService.CreateAccessTokenById(refreshToken.UserID, roles);

            refreshToken.Token = _tokenService.GenerateRefreshToken();


            await _context.SaveChangesAsync();

            return new TokenResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
            };
        }

        public async Task Logout(string? token, ClaimsPrincipal user)
        {
            if (token == null || await _context.BlacklistTokens.FindAsync(token) != null)
                throw new UnauthorizedAccessException();

            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            var blacklistToken = new BlacklistTokenDB
            {
                Token = token
            };

            await _tokenService.HandleTokens(new Guid(userId), Guid.Empty);

            _context.BlacklistTokens.Add(blacklistToken);
            await _context.SaveChangesAsync();
        }

        public async Task<EntrantProfileDTO> EditEntrantProfile(ClaimsPrincipal user, EntrantProfileChangeDTO changes, string token) // добавить доки 
        {
            var entrantId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundEntrant = await _usefulAuthService.getEntrantById(new Guid(entrantId));
            
            if (changes.Name != null) { foundEntrant.Name = changes.Name; }
            if (changes.Email != null) { await _usefulAuthService.CheckEmailIfUsed(changes.Email); foundEntrant.Email = changes.Email; }
            if (changes.Password != null) { foundEntrant.Password = _hasherService.HashPassword(changes.Password); }
            if (changes.BirthDate != null) { foundEntrant.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.Gender != null) { foundEntrant.Gender = (bool)changes.Gender; }
            if (changes.Citizenship != null) { foundEntrant.Citizenship = (MyLib.enums.Citizenship)changes.Citizenship; }
            if (changes.PhoneNumber != null) { foundEntrant.PhoneNumber = changes.PhoneNumber; }
            await _context.SaveChangesAsync();
            return (foundEntrant.ToEntrantProfileDTO(
                await _usefulAuthService.getEdDocId(null, token),
                await _usefulAuthService.getPassportId(null, token)));
        }

        public async Task<EntrantProfileDTO> GetMyEntrantProfile(ClaimsPrincipal user, string token)
        {
            var entrantId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundEntrant = await _usefulAuthService.getEntrantById(new Guid(entrantId));
            return (foundEntrant.ToEntrantProfileDTO(
                await _usefulAuthService.getEdDocId(null, token), 
                await _usefulAuthService.getPassportId(null,token))); 
        }

        public async Task<EntrantProfileDTO> ManagerGetEntrantProfile(Guid userId, string token) 
        { 
            var foundEntrant = await _usefulAuthService.getEntrantById(userId);
            return (foundEntrant.ToEntrantProfileDTO(
                await _usefulAuthService.getEdDocId(null, token),
                await _usefulAuthService.getPassportId(null, token)));
        }



        public async Task<ManagerProfileDTO> GetMyManagerProfile(ClaimsPrincipal user)
        {
            var managerId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundManager = await _usefulAuthService.getManagerProfile(new Guid(managerId));
            return (foundManager.ToManagerProfileDTO()); 
        }


        public async Task<ManagerProfileDTO> ChangeMyManagerProfile(ClaimsPrincipal user, ManagerProfileChangeDTO changes)
        {
            var managerId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundManager = await _usefulAuthService.getManagerProfile(new Guid(managerId));
            if (changes.Email != null) { await _usefulAuthService.CheckEmailIfUsed(changes.Email);  foundManager.Email = changes.Email; }
            if (changes.Name != null) { foundManager.Name = changes.Name; }
            if (changes.Password != null) { foundManager.Password = _hasherService.HashPassword(changes.Password); }
            await _context.SaveChangesAsync();

            return (foundManager.ToManagerProfileDTO());
        }



        public async Task<EntrantProfileDTO> ManagerChangeEnrantProfile(ClaimsPrincipal user, Guid userId, EntrantProfileChangeByManagerDTO changes, string token) //?
        {


            var foundEntrant = await _usefulAuthService.getEntrantById(userId);
            if (!user.IsInRole("MainManager") && !user.IsInRole("Admin"))
            { await _usefulAuthService.CheckManagerStudentPair(userId, token); }

            if (changes.Name != null) { foundEntrant.Name = changes.Name; }
            if (changes.Email != null) { await _usefulAuthService.CheckEmailIfUsed(changes.Email); foundEntrant.Email = changes.Email; }
            if (changes.BirthDate != null) { foundEntrant.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.Gender != null) { foundEntrant.Gender = (bool)changes.Gender; }
            if (changes.Citizenship != null) { foundEntrant.Citizenship = (MyLib.enums.Citizenship)changes.Citizenship; }
            if (changes.PhoneNumber != null) { foundEntrant.PhoneNumber = changes.PhoneNumber; }
            await _context.SaveChangesAsync();

            return (foundEntrant.ToEntrantProfileDTO(
                await _usefulAuthService.getEdDocId(null, token),
                await _usefulAuthService.getPassportId(null, token)));
        }

        public async  Task<List<ManagerProfileDTO>> GetManagers(bool? onlyMainManagers)
        {
            IQueryable<ManagerProfileDB> query = _context.Managers;
            if(onlyMainManagers !=null)
            {
                if(onlyMainManagers == true)
                {
                    query = query.Where(el => el.IsMain == true);
                }
                else
                {
                    query = query.Where(el => el.IsMain == false);
                }
            }
            var adminsId =  await _context.Admins.Select(el => el.Id).ToListAsync();
            List<ManagerProfileDB> managerProfiles = await query.ToListAsync();
            List<ManagerProfileDTO> managerProfileDTOs = managerProfiles.Where(el => !adminsId.Contains(el.Id)).OrderBy(el=> el.Name).Select(el => el.ToManagerProfileDTO()).ToList();
            return managerProfileDTOs;

        }

        public async Task<ManagerProfileDTO> AdminCreateManager( AdminCreateManagerDTO create, string token)
        {
            await _usefulAuthService.CheckEmailIfUsed(create.Email);
            ManagerProfileDB newManager = new ManagerProfileDB
            {
                Id = Guid.NewGuid(),
                Name = create.Name,
                Email = create.Email,
                Password = _hasherService.HashPassword(create.Password),
                IsMain = create.IsMain
            };
            if(create.FacultyId != null)
            {
                await _usefulAuthService.CheckFacultyId((Guid)create.FacultyId, token);
                newManager.FacultyId = create.FacultyId;
            }
            await _context.Managers.AddAsync(newManager);

            await _context.SaveChangesAsync();
            return newManager.ToManagerProfileDTO();
        }

        public  async Task<ManagerProfileDTO> AdminChangeManager(Guid id, AdminChangeManagerDTO change)
        {
            var manager = await _usefulAuthService.getManagerProfile(id);
            if (change.Name != null) { manager.Name = change.Name; }
            if (change.Email != null && manager.Email != change.Email) { await _usefulAuthService.CheckEmailIfUsed(change.Email); manager.Email = change.Email; }
            if (change.Password != null) { manager.Password = _hasherService.HashPassword(change.Password); }
            if (change.IsMain != null) { manager.IsMain = (bool)change.IsMain; }
            
            await _context.SaveChangesAsync();
            return manager.ToManagerProfileDTO();
        }

        public async Task DeleteManager(Guid id, string token)
        {
            var manager = await _usefulAuthService.getManagerProfile(id);
            await _usefulAuthService.DeleteManagerMentions(id, token);
            _context.Managers.Remove(manager);
            await _context.SaveChangesAsync();
        }
}
}
