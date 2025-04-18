using Microsoft.EntityFrameworkCore;
using MyLib.Data;
using MyLib.DTO;
using System.Security.Claims;
using University.Constants;
using University.Data;
using University.DTO;
using University.Exceptions;

namespace Documents.Services.ServisesImplementations
{
    public class DocumentsServiceImpl : IDocumentsService
    {

        private readonly DataContext _context;

        public DocumentsServiceImpl(DataContext context)
        {
            _context = context;

        }

        public async Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                throw new UnauthorizedAccessException();
            if (await CheckPassportIfExisted(new Guid(userId)) == true)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EMAIL_IS_ALREADY_USED);
            }
            PassportDB newPassport = new PassportDB
            {
                UserId = new Guid(userId),
                Number = passport.Number,
                BirthDate =  passport.BirthDate,
                IssuedByWhom = passport.IssuedByWhom,
                WhenIssued = passport.WhenIssued
            };
            _context.Passports.Add(newPassport);
            return (newPassport);
        }
        public async Task<PassportDB> EntrantChangePassport(PassportChangeDTO changes, ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                throw new UnauthorizedAccessException();

            var passport = await _context.Passports.FirstOrDefaultAsync(p => p.UserId == new Guid(userId));
            if (passport == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.PASSPORT_DOES_NOT_EXIST); }

            if (changes.Number != null) { passport.Number = (int)changes.Number; }
            if (changes.BirthDate != null) { passport.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.IssuedByWhom != null) { passport.IssuedByWhom = changes.IssuedByWhom; }
            if (changes.WhenIssued != null) { passport.WhenIssued = (DateOnly)changes.WhenIssued; }
            await _context.SaveChangesAsync();
            return (passport);
        }



        private async Task<bool> CheckPassportIfExisted(Guid userId)
        {
            var foundPassport = await _context.Passports.FirstOrDefaultAsync(e => e.UserId == userId);
            if (foundPassport != null)
            {
                return true;
            }
            return false;
        }
    }
}
