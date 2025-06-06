using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLib.Constants;
using MyLib.Data;
using MyLib.Data.Short;
using MyLib.DTO;
using MyLib.enums;
using MyLib.Exceptions;
using MyLib.UniversalUsefulService;
using System.IO;
using System.Security.Claims;


namespace Documents.Services.ServisesImplementations
{
    public class DocumentsServiceImpl : IDocumentsService
    {

        private readonly DataContext _context;
        private readonly IUsefulService _usefulService;
        private readonly HttpClient _httpClient;
        public DocumentsServiceImpl(DataContext context, IUsefulService usefulService, HttpClient httpClient)
        {
            _context = context;
            _usefulService = usefulService;
            _httpClient = httpClient;
        }

        public async Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            if (await _usefulService.CheckPassportIfExisted(new Guid(userId)) == true)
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
            await _context.SaveChangesAsync();
            return (newPassport);
        }
        public async Task<PassportDB> EntrantChangePassport(PassportChangeDTO changes, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            var passport = await _usefulService.GetPassportByUserId(new Guid(userId));


            if (changes.Number != null) { passport.Number = (int)changes.Number; }
            if (changes.BirthDate != null) { passport.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.IssuedByWhom != null) { passport.IssuedByWhom = changes.IssuedByWhom; }
            if (changes.WhenIssued != null) { passport.WhenIssued = (DateOnly)changes.WhenIssued; }
            await _context.SaveChangesAsync();
            return (passport);
        }
        public async Task<PassportDB> EntrantGetHisPassport( ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var passport = await _usefulService.GetPassportByUserId(new Guid(userId));
            return (passport);
        }

        public async Task<PassportDB> ManagerGetPassport(Guid userId)
        {
            var passport = await _usefulService.GetPassportByUserId(userId);
            return (passport);
        }

        public async Task<EducationDocumentDBShort> EntrantCreateEducationDoc(CreateEducationDocument doc, ClaimsPrincipal user, string token) 
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            if (await _usefulService.CheckEducationDocIfExisted(new Guid(userId)) == true)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_ALREADY_EXIST);
            }
            await _usefulService.validEdDocType(doc.EducationDocumentId, token);
            EducationDocumentDBShort newDoc = new EducationDocumentDBShort
            {
                UserId = new Guid(userId),
                EducationDocumentTypeModelId = doc.EducationDocumentId
            };
            _context.EducationDocuments.Add(newDoc);
            await _context.SaveChangesAsync();
            return (newDoc);
        }
        public async Task<EducationDocumentDBShort> EntrantChangeEducationDoc(ChangeEducationDocument changes, ClaimsPrincipal user, string token)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));

            await _usefulService.validEdDocType(changes.EducationDocumentId, token);
            educationDoc.EducationDocumentTypeModelId = changes.EducationDocumentId;
            await _context.SaveChangesAsync();

            return (educationDoc);
        }
        public async Task<EducationDocumentDBShort> EntrantGetHisEducationDoc(ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));
            return (educationDoc);
        }
        public async Task<EducationDocumentDBShort> ManagerGetEducationDocument(Guid userId)
        {
            var educationDoc = await _usefulService.GetEducationDocByUserId(userId);
            return (educationDoc);
        }
        //Менеджер может просматривать данные(и фото) всех абитуриентов, но редактировать только тех абитуриентов, для которых он назначен менеджером. VVV
        //?
        public async Task<PassportDB> ManagerChangePassport(PassportChangeDTO changes, Guid entrantId, ClaimsPrincipal user, string token)
        {
            if (!user.IsInRole("MainManager") && !user.IsInRole("Admin"))
            { await _usefulService.CheckManagerStudentPair(entrantId, token); }

            var passport = await _usefulService.GetPassportByUserId(entrantId);
            if (changes.Number != null) { passport.Number = (int)changes.Number; }
            if (changes.BirthDate != null) { passport.BirthDate = (DateOnly)changes.BirthDate; }
            if (changes.IssuedByWhom != null) { passport.IssuedByWhom = changes.IssuedByWhom; }
            if (changes.WhenIssued != null) { passport.WhenIssued = (DateOnly)changes.WhenIssued; }
            await _context.SaveChangesAsync();
            return (passport);
        }

        public async Task<EducationDocumentDBShort> ManagerChangeEducationDoc(ChangeEducationDocument changes, Guid entrantId, ClaimsPrincipal user, string token)
        {
            if (!user.IsInRole("MainManager") && !user.IsInRole("Admin"))
            { await _usefulService.CheckManagerStudentPair(entrantId, token); }

            var educationDoc = await _usefulService.GetEducationDocByUserId(entrantId);
            await _usefulService.validEdDocType(changes.EducationDocumentId, token);
            educationDoc.EducationDocumentTypeModelId = changes.EducationDocumentId;
            await _context.SaveChangesAsync();
            return (educationDoc);
        }
        //Менеджер может просматривать данные(и фото) всех абитуриентов, но редактировать только тех абитуриентов, для которых он назначен менеджером. ^^^


        public async Task<Guid> EntrantAddFile(IFormFile uploadedFile, ScanType scanType, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            if (!Directory.Exists("/Files"))
            { Directory.CreateDirectory("/Files"); }
            if (!_usefulService.IsValidImageHeader(uploadedFile))
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_FILE_TYPE);
            }
            Guid fileId = Guid.NewGuid();
            string fileName = fileId.ToString() +uploadedFile.FileName ;

            string path = "/Files/" + fileName;

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await uploadedFile.CopyToAsync(fileStream);
            }
            FileDB file = new FileDB { Name = fileName, Path = path, Id = fileId };
            _context.Files.Add(file);
            if(scanType == ScanType.Passport)
            {
                var passport = await _usefulService.GetPassportByUserId(new Guid(userId));
                if (passport.FileId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.FILE_ALREADY_EXIST); }
                passport.FileId = file.Id;
            }
            else if(scanType == ScanType.EducationDocument)
            {
                var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));
                if (educationDoc.FileId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.FILE_ALREADY_EXIST); }
                educationDoc.FileId = file.Id;
            }
            await _context.SaveChangesAsync();
            return (file.Id);
        }

        public async Task<Guid> ManagerAddFile(IFormFile uploadedFile,Guid entrantId, ScanType scanType, ClaimsPrincipal user, string token)
        {
            if (!user.IsInRole("MainManager") && !user.IsInRole("Admin"))
            { await _usefulService.CheckManagerStudentPair(entrantId, token); }

            if (!Directory.Exists("/Files"))
            { Directory.CreateDirectory("/Files"); }
            if (!_usefulService.IsValidImageHeader(uploadedFile))
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_FILE_TYPE);
            }
            Guid fileId = Guid.NewGuid();
            string fileName = fileId.ToString() + uploadedFile.FileName;

            string path = "/Files/" + fileName;

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await uploadedFile.CopyToAsync(fileStream);
            }
            FileDB file = new FileDB { Name = fileName, Path = path, Id = fileId };
            _context.Files.Add(file);
            if (scanType == ScanType.Passport)
            {
                var passport = await _usefulService.GetPassportByUserId(entrantId);
                if (passport.FileId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.FILE_ALREADY_EXIST); }
                passport.FileId = file.Id;
            }
            else if (scanType == ScanType.EducationDocument)
            {
                var educationDoc = await _usefulService.GetEducationDocByUserId(entrantId);
                if (educationDoc.FileId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.FILE_ALREADY_EXIST); }
                educationDoc.FileId = file.Id;
            }
            await _context.SaveChangesAsync();
            return (file.Id);
        }
        public async Task EntrantDeleteFile( ScanType scanType, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            if (scanType == ScanType.Passport)
            {
                var passport = await _usefulService.GetPassportByUserId(new Guid(userId));
                await _usefulService.DeleteFile(passport.FileId);
                passport.FileId = null;
            }
            else if (scanType == ScanType.EducationDocument)
            {
                var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));
                await _usefulService.DeleteFile(educationDoc.FileId);
                educationDoc.FileId = null;
            }

            await _context.SaveChangesAsync();
        }
        public async Task ManagerDeleteFile(ScanType scanType, Guid entrantId, ClaimsPrincipal user, string token)
        {
            if (!user.IsInRole("MainManager") && !user.IsInRole("Admin"))
            { await _usefulService.CheckManagerStudentPair(entrantId, token); }

            if (scanType == ScanType.Passport)
            {
                var passport = await _usefulService.GetPassportByUserId(entrantId);
                await _usefulService.DeleteFile(passport.FileId);
                passport.FileId = null;
            }
            else if (scanType == ScanType.EducationDocument)
            {
                var educationDoc = await _usefulService.GetEducationDocByUserId(entrantId);
                await _usefulService.DeleteFile(educationDoc.FileId);
                educationDoc.FileId = null;
            }

            await _context.SaveChangesAsync();
        }


        public async Task<(byte[]? Content, string ContentType, string FileName)> EntrantGetFile(ScanType scanType, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);

            if (scanType == ScanType.Passport)
            {
                var passport = await _usefulService.GetPassportByUserId(new Guid(userId));
                return (await _usefulService.GetFileToAPI(passport.FileId));
            }

            else 
            {
                var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));
                return (await _usefulService.GetFileToAPI(educationDoc.FileId));
            }


        }



        public async Task<(byte[]? Content, string ContentType, string FileName)> GetFile(Guid fileId)
        {

            var fileDB = await _context.Files.FindAsync(fileId); 

            if (fileDB == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
            }

            string filePath = fileDB.Path; 
            if (!System.IO.File.Exists(filePath))
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_FILE_PATH);
            }
            return (await System.IO.File.ReadAllBytesAsync(filePath), _usefulService.GetContentTypeFromFileName(fileDB.Name), fileDB.Name);
        }


    }
}
