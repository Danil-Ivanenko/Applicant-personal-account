using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using University.Constants;
using University.Data;
using University.DTO;
using University.Exceptions;

using MyLib.DTO;
using MyLib.Extensions;
using MyLib.UniversalUsefulService;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using MyLib.Data;
using static System.Net.WebRequestMethods;

namespace University.Services.ServisesImplementations
{
    public class UserServiceImpl : IUserService
    {

        private readonly DataContext _context;
        private readonly IHasherService _hasherService;
        private readonly ITokenService _tokenService;
        private readonly HttpClient _httpClient;

        public UserServiceImpl(DataContext context, IHasherService hasherService, ITokenService tokenService, HttpClient httpClient)
        {
            _context = context;
            _hasherService = hasherService;
            _tokenService = tokenService;
            _httpClient = httpClient;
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
            
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
            
        }

        public async Task<TokenResponseDTO> RegisterEntrant(EntrantRegisterDTO user)
        {
            await CheckEmailIfUsed(user.Email);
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
        public async Task<EntrantProfileDTO> EditEntrantProfile(ClaimsPrincipal user, EntrantProfileChangeDTO changes)
        {
            var entrantId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == new Guid(entrantId));
            if (changes.Name != null) { foundEntrant.Name = changes.Name; }
            if (changes.Email != null) { await CheckEmailIfUsed(changes.Email); foundEntrant.Email = changes.Email; }
            if (changes.Password != null) { foundEntrant.Password = _hasherService.HashPassword(changes.Password); }
            if (changes.BirthDate != null) { foundEntrant.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.Gender != null) { foundEntrant.Gender = (bool)changes.Gender; }
            if (changes.Citizenship != null) { foundEntrant.Citizenship = (enums.Citizenship)changes.Citizenship; }
            if (changes.PhoneNumber != null) { foundEntrant.PhoneNumber = changes.PhoneNumber; }
            await _context.SaveChangesAsync();
            return (foundEntrant.ToEntrantProfileDTO(null,null)); // добавить доки 
        }

        public async Task<EntrantProfileDTO> GetMyEntntProfile(ClaimsPrincipal user, string? token)
        {
            var entrantId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == new Guid(entrantId));

 

            return (foundEntrant.ToEntrantProfileDTO(await getEdDocId( token), await getPassportId(null,token))); // добавить доки 
        }

        public async Task<EntrantProfileDTO> ManagerGetEnrantProfile(Guid userId, string? token)
        {
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == userId);
            
            return (foundEntrant.ToEntrantProfileDTO(null, await getPassportId(userId, token)));
        }




        public async Task<string> getToken(ClaimsPrincipal user, string? token)
        {
            
            var entrantId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == new Guid(entrantId));

            Guid? passportId = null;
            using (var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7039/Documents/test"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                Guid? data = JsonSerializer.Deserialize<Guid>(responseBody);
                passportId = data;

            }

            return (passportId.ToString());
        }

        public async Task<ManagerProfileDTO> GetMyManagerProfile(ClaimsPrincipal user)
        {
            var managerId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (managerId == null)
                throw new UnauthorizedAccessException();
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Id == new Guid(managerId));
            return (foundManager.ToManagerProfileDTO()); 
        }


        public async Task<ManagerProfileDTO> ChangeMyManagerProfile(ClaimsPrincipal user, ManagerProfileChangeDTO changes)
        {
            var managerId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Id == new Guid(managerId));
            if (changes.Email != null) { await CheckEmailIfUsed(changes.Email);  foundManager.Email = changes.Email; }
            if (changes.Name != null) { foundManager.Name = changes.Name; }
            if (changes.Password != null) { foundManager.Password = _hasherService.HashPassword(changes.Password); }
            await _context.SaveChangesAsync();

            return (foundManager.ToManagerProfileDTO());
        }

        

        public async Task<EntrantProfileDTO> ManagerChangeEnrantProfile(Guid userId, EntrantProfileChangeByManagerDTO changes)
        {


            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == userId);
            if (foundEntrant == null) { throw new CredentialsException(ErrorTitles.INVALID_ACTION, ErrorMessages.KEY_NOT_FOUND);  }

            if (changes.Name != null) { foundEntrant.Name = changes.Name; }
            if (changes.Email != null) { await CheckEmailIfUsed(changes.Email);  foundEntrant.Email = changes.Email; }
            if (changes.BirthDate != null) { foundEntrant.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.Gender != null) { foundEntrant.Gender = (bool)changes.Gender; }
            if (changes.Citizenship != null) { foundEntrant.Citizenship = (enums.Citizenship)changes.Citizenship; }
            if (changes.PhoneNumber != null) { foundEntrant.PhoneNumber = changes.PhoneNumber; }
            await _context.SaveChangesAsync();

            return (foundEntrant.ToEntrantProfileDTO(null, null)); // добавить доки 
        }

        private async Task CheckEmailIfUsed(string email)
        {
            var foundEntrantByEmail = await _context.Entrants.FirstOrDefaultAsync(u => u.Email == email);
            var foundMangerByEmail = await _context.Managers.FirstOrDefaultAsync(u => u.Email == email);

            if (foundEntrantByEmail != null || foundMangerByEmail != null)
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EMAIL_IS_ALREADY_USED);
        }

        private async Task<Guid?>getPassportId(Guid? userId, string? token)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, 
                userId == null ? "https://localhost:7039/Documents/entrant-get-passport"
                : $"https://localhost:7039/Documents/manager-get-education-doc/{userId}"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                PassportDB? data = JsonSerializer.Deserialize<PassportDB>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null || data.UserId == Guid.Empty)
                {
                    return null; // Возвращаем null, если data null или UserId пустой
                }
                return data.UserId;
            }
        }


        private async Task<Guid?> getEdDocId(string? token)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7039/Documents/entrant-get-education-doc"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                EducationDocumentDB? data = JsonSerializer.Deserialize<EducationDocumentDB>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null || data.UserId == Guid.Empty)
                {
                    return null; 
                }
                return data.UserId;
            }
        }


    }
}
