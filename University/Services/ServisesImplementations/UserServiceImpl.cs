using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using University.Constants;
using University.Data;
using University.DTO;
using University.Exceptions;

namespace University.Services.ServisesImplementations
{
    public class UserServiceImpl : IUserService
    {

        private readonly DataContext _context;
        private readonly IHasherService _hasherService;
        private readonly ITokenService _tokenService;
        public UserServiceImpl(DataContext context, IHasherService hasherService, ITokenService tokenService)
        {
            _context = context;
            _hasherService = hasherService;
            _tokenService = tokenService;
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
            await CheckEntrantEmailIfUsed(user.Email);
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

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                throw new UnauthorizedAccessException();

            var blacklistToken = new BlacklistTokenDB
            {
                Token = token
            };

            await _tokenService.HandleTokens(new Guid(userId), Guid.Empty);

            _context.BlacklistTokens.Add(blacklistToken);
            await _context.SaveChangesAsync();
        }


        private async Task CheckEntrantEmailIfUsed(string email)
        {
            var foundUserByEmail = await _context.Entrants.FirstOrDefaultAsync(u => u.Email == email);

            if (foundUserByEmail != null)
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EMAIL_IS_ALREADY_USED);
        }
    }
}
