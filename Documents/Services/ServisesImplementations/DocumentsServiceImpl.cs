using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLib.Data;
using MyLib.DTO;
using System.IO;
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
        private readonly IWebHostEnvironment _appEnvironment;
        public DocumentsServiceImpl(DataContext context, IWebHostEnvironment appEnvironment)
        {
            _context = context;
            _appEnvironment = appEnvironment;
        }

        public async Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user)
        {
            var userId = GetUserIdFromClaimsPrincipal(user);

            if (await CheckPassportIfExisted(new Guid(userId)) == true)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.PASSPORT_ALREADY_EXIST);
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
            var userId = GetUserIdFromClaimsPrincipal(user);

            var passport = await GetPassportByUserId(new Guid(userId));


            if (changes.Number != null) { passport.Number = (int)changes.Number; }
            if (changes.BirthDate != null) { passport.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.IssuedByWhom != null) { passport.IssuedByWhom = changes.IssuedByWhom; }
            if (changes.WhenIssued != null) { passport.WhenIssued = (DateOnly)changes.WhenIssued; }
            await _context.SaveChangesAsync();
            return (passport);
        }
        public async Task<PassportDB> EntrantGetHisPassport( ClaimsPrincipal user)
        {
            var userId = GetUserIdFromClaimsPrincipal(user);
            var passport = await GetPassportByUserId(new Guid(userId));
            return (passport);
        }

        public async Task<EducationDocumentDB> EntrantCreateEducationDoc(CreateEducationDocument doc, ClaimsPrincipal user)
        {
            var userId = GetUserIdFromClaimsPrincipal(user);
            if (await CheckEducationDocIfExisted(new Guid(userId)) == true)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_ALREADY_EXIST);
            }
            var educationDocType = await GetEducationDocType(doc.EducationDocumentId);
            EducationDocumentDB newDoc = new EducationDocumentDB
            {
                UserId = new Guid(userId),
                EducationDocumentType = educationDocType
            };
            _context.EducationDocuments.Add(newDoc);
            return (newDoc);
        }
        public async Task<EducationDocumentDB> EntrantChangeEducationDoc(ChangeEducationDocument changes, ClaimsPrincipal user)
        {
            var userId = GetUserIdFromClaimsPrincipal(user);

            var educationDoc = await GetEducationDocByUserId(new Guid(userId));

            var educationDocType = await GetEducationDocType(changes.EducationDocumentId);

            educationDoc.EducationDocumentType = educationDocType;
            await _context.SaveChangesAsync();

            return (educationDoc);
        }
        public async Task<EducationDocumentDB> EntrantGetHisEducationDoc(ClaimsPrincipal user)
        {
            var userId = GetUserIdFromClaimsPrincipal(user);
            var educationDoc = await GetEducationDocByUserId(new Guid(userId));
            return (educationDoc);
        }

        public async Task<PassportDB> ManagerChangePassport(PassportChangeDTO changes, Guid entrantId)
        {

            var passport = await GetPassportByUserId(entrantId);
            if (changes.Number != null) { passport.Number = (int)changes.Number; }
            if (changes.BirthDate != null) { passport.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.IssuedByWhom != null) { passport.IssuedByWhom = changes.IssuedByWhom; }
            if (changes.WhenIssued != null) { passport.WhenIssued = (DateOnly)changes.WhenIssued; }
            await _context.SaveChangesAsync();
            return (passport);
        }

        public async Task<EducationDocumentDB> ManagerChangeEducationDoc(ChangeEducationDocument changes, Guid entrantId)
        {
            var educationDoc = await GetEducationDocByUserId(entrantId);
            var educationDocType = await GetEducationDocType(changes.EducationDocumentId);
            educationDoc.EducationDocumentType = educationDocType;
            await _context.SaveChangesAsync();
            return (educationDoc);
        }

        public async Task AddFile(IFormFile uploadedFile)
        {
            if (!Directory.Exists("/Files"))
            { Directory.CreateDirectory("/Files"); }

            string path = "/Files/" + uploadedFile.FileName;

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await uploadedFile.CopyToAsync(fileStream);
            }
            FileDB file = new FileDB { Name = uploadedFile.FileName, Path = path, Id = Guid.NewGuid() };
            _context.Files.Add(file);
            await _context.SaveChangesAsync();

        }

        public async Task<(byte[]? Content, string ContentType, string FileName)> Ge1tFile(Guid fileId)
        {

            var fileDB = await _context.Files.FindAsync(fileId); 

            if (fileDB == null)
            {
                 
            }

            string filePath = fileDB.Path; 
            if (!System.IO.File.Exists(filePath))
            {

               
            }
            return (System.IO.File.ReadAllBytes(filePath), "image/png", fileDB.Name);
        }


        //Полезные функции
        private string GetUserIdFromClaimsPrincipal(ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                throw new UnauthorizedAccessException();
            return userId;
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
        private async Task<bool> CheckEducationDocIfExisted(Guid userId)
        {
            var foundDoc = await _context.EducationDocuments.FirstOrDefaultAsync(e => e.UserId == userId);
            if (foundDoc != null)
            {
                return true;
            }
            return false;
        }

        private async Task<PassportDB> GetPassportByUserId(Guid userId)
        {
            var foundPassport = await _context.Passports.FirstOrDefaultAsync(e => e.UserId == userId);
            if (foundPassport != null)
            {
                return foundPassport;
            }
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.PASSPORT_DOES_NOT_EXIST);
        }
        private async Task<EducationDocumentDB> GetEducationDocByUserId(Guid userId)
        {
            var educationDoc = await _context.EducationDocuments.FirstOrDefaultAsync(d => d.UserId == userId);
            if (educationDoc == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_DOES_NOT_EXIST);
            }
            return educationDoc;
        }
        private async Task<EducationDocumentTypeModel> GetEducationDocType(Guid id)
        {
            var educationDocType = await _context.EducationDocumentTypeModels.FirstOrDefaultAsync(d => d.Id == id);
            if (educationDocType == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_DOES_NOT_EXIST); }
            return educationDocType;

        }
    }
}
