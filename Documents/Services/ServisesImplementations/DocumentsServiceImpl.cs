using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLib.Data;
using MyLib.DTO;
using MyLib.enums;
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
        private readonly IUsefulService _usefulService;
        public DocumentsServiceImpl(DataContext context, IUsefulService usefulService)
        {
            _context = context;
            _usefulService = usefulService;
        }

        public async Task<PassportDB> EntrantCreatePassport(CreatePassportDTO passport, ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);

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
            return (newPassport);
        }
        public async Task<PassportDB> EntrantChangePassport(PassportChangeDTO changes, ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);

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
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);
            var passport = await _usefulService.GetPassportByUserId(new Guid(userId));
            return (passport);
        }

        public async Task<PassportDB> ManagerGetPassport(Guid userId)
        {
            var passport = await _usefulService.GetPassportByUserId(userId);
            return (passport);
        }

        public async Task<EducationDocumentDB> EntrantCreateEducationDoc(CreateEducationDocument doc, ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);
            if (await _usefulService.CheckEducationDocIfExisted(new Guid(userId)) == true)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_ALREADY_EXIST);
            }
            var educationDocType = await _usefulService.GetEducationDocType(doc.EducationDocumentId);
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
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);

            var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));

            var educationDocType = await _usefulService.GetEducationDocType(changes.EducationDocumentId);

            educationDoc.EducationDocumentType = educationDocType;
            await _context.SaveChangesAsync();

            return (educationDoc);
        }
        public async Task<EducationDocumentDB> EntrantGetHisEducationDoc(ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);
            var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));
            return (educationDoc);
        }
        public async Task<EducationDocumentDB> ManagerGetEducationDocument(Guid userId)
        {
            var educationDoc = await _usefulService.GetEducationDocByUserId(userId);
            return (educationDoc);
        }
        //Менеджер может просматривать данные(и фото) всех абитуриентов, но редактировать только тех абитуриентов, для которых он назначен менеджером. VVV

        //public async Task<PassportDB> ManagerChangePassport(PassportChangeDTO changes, Guid entrantId)
        //{

        //    var passport = await GetPassportByUserId(entrantId);
        //    if (changes.Number != null) { passport.Number = (int)changes.Number; }
        //    if (changes.BirthDate != null) { passport.BirthDate = (DateOnly)changes.BirthDate; }
        //    if (changes.IssuedByWhom != null) { passport.IssuedByWhom = changes.IssuedByWhom; }
        //    if (changes.WhenIssued != null) { passport.WhenIssued = (DateOnly)changes.WhenIssued; }
        //    await _context.SaveChangesAsync();
        //    return (passport);
        //}

        //public async Task<EducationDocumentDB> ManagerChangeEducationDoc(ChangeEducationDocument changes, Guid entrantId)
        //{
        //    var educationDoc = await GetEducationDocByUserId(entrantId);
        //    var educationDocType = await GetEducationDocType(changes.EducationDocumentId);
        //    educationDoc.EducationDocumentType = educationDocType;
        //    await _context.SaveChangesAsync();
        //    return (educationDoc);
        //}
        //Менеджер может просматривать данные(и фото) всех абитуриентов, но редактировать только тех абитуриентов, для которых он назначен менеджером. ^^^


        public async Task<Guid> EntrantAddFile(IFormFile uploadedFile, ScanType scanType, ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);
            if (!Directory.Exists("/Files"))
            { Directory.CreateDirectory("/Files"); }
            if (!_usefulService.IsValidImageHeader(uploadedFile))
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_FILE_TYPE);
            }
            Guid fileId = Guid.NewGuid();
            string fileName = uploadedFile.FileName + fileId.ToString();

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
        public async Task EntrantDeleteFile( ScanType scanType, ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);

            if (scanType == ScanType.Passport)
            {
                var passport = await _usefulService.GetPassportByUserId(new Guid(userId));
                await _usefulService.DeleteFile(passport.FileId);
            }
            else if (scanType == ScanType.EducationDocument)
            {
                var educationDoc = await _usefulService.GetEducationDocByUserId(new Guid(userId));
                await _usefulService.DeleteFile(educationDoc.FileId);
            }

        }

        public async Task<(byte[]? Content, string ContentType, string FileName)> EntrantGetFile(ScanType scanType, ClaimsPrincipal user)
        {
            var userId = _usefulService.GetUserIdFromClaimsPrincipal(user);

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



        public async Task<Guid> AddFile(IFormFile uploadedFile)
        {
            if (!Directory.Exists("/Files"))
            { Directory.CreateDirectory("/Files"); }
            if (!_usefulService.IsValidImageHeader(uploadedFile))
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_FILE_TYPE);
            }
            Guid fileId = Guid.NewGuid();
            string fileName = uploadedFile.FileName + fileId.ToString();

            string path = "/Files/" + fileName;

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await uploadedFile.CopyToAsync(fileStream);
            }
            FileDB file = new FileDB { Name = fileName, Path = path, Id = fileId };
            _context.Files.Add(file);
            await _context.SaveChangesAsync();
            return (fileId);
        }

        public async Task<(byte[]? Content, string ContentType, string FileName)> Ge1tFile(Guid fileId)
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


        //Полезные функции
        //private string GetUserIdFromClaimsPrincipal(ClaimsPrincipal user)
        //{
        //    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //    if (userId == null)
        //        throw new UnauthorizedAccessException();
        //    return userId;
        //}
        //private async Task<bool> CheckPassportIfExisted(Guid userId)
        //{
        //    var foundPassport = await _context.Passports.FirstOrDefaultAsync(e => e.UserId == userId);
        //    if (foundPassport != null)
        //    {
        //        return true;
        //    }
        //    return false;
        //}
        //private async Task<bool> CheckEducationDocIfExisted(Guid userId)
        //{
        //    var foundDoc = await _context.EducationDocuments.FirstOrDefaultAsync(e => e.UserId == userId);
        //    if (foundDoc != null)
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        //private async Task<PassportDB> GetPassportByUserId(Guid userId)
        //{
        //    var foundPassport = await _context.Passports.FirstOrDefaultAsync(e => e.UserId == userId);
        //    if (foundPassport != null)
        //    {
        //        return foundPassport;
        //    }
        //    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.PASSPORT_DOES_NOT_EXIST);
        //}
        //private async Task<EducationDocumentDB> GetEducationDocByUserId(Guid userId)
        //{
        //    var educationDoc = await _context.EducationDocuments.FirstOrDefaultAsync(d => d.UserId == userId);
        //    if (educationDoc == null)
        //    {
        //        throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_DOES_NOT_EXIST);
        //    }
        //    return educationDoc;
        //}
        //private async Task<EducationDocumentTypeModel> GetEducationDocType(Guid id)
        //{
        //    var educationDocType = await _context.EducationDocumentTypeModels.FirstOrDefaultAsync(d => d.Id == id);
        //    if (educationDocType == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_DOES_NOT_EXIST); }
        //    return educationDocType;

        //}
        //private async Task<(byte[]? Content, string ContentType, string FileName)> GetFileToAPI(Guid? fileId)
        //{

        //    var fileDB = await _context.Files.FindAsync(fileId);

        //    if (fileDB == null)
        //    {
        //        throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
        //    }

        //    string filePath = fileDB.Path;
        //    if (!System.IO.File.Exists(filePath))
        //    {
        //        throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_FILE_PATH);
        //    }
        //    return (await System.IO.File.ReadAllBytesAsync(filePath), GetContentTypeFromFileName(fileDB.Name), fileDB.Name);
        //}

        //private async Task DeleteFile(Guid? fileId)
        //{
        //    var fileDB = await _context.Files.FindAsync(fileId);
        //    if (fileDB == null)
        //    {
        //        throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
        //    }
        //    File.Delete(fileDB.Path);
        //    _context.Files.Remove(fileDB);
        //    await _context.SaveChangesAsync();
        //}
        //private bool IsValidImageHeader(IFormFile file)
        //{
        //    using (var stream = file.OpenReadStream())
        //    {
               
        //        var pngHeader = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        //        var jpgHeader = new byte[] { 0xFF, 0xD8, 0xFF };
               

        //        byte[] buffer = new byte[8];  

        //        stream.Read(buffer, 0, buffer.Length);


        //        if (StartsWith(buffer, pngHeader))
        //        {
        //            return true;
        //        }

        //        if (StartsWith(buffer, jpgHeader))
        //        {
        //            return true;
        //        }

        //        return false;
        //    }
        //}

        //private bool StartsWith(byte[] buffer, byte[] header)
        //{
        //    if (buffer.Length < header.Length)
        //    {
        //        return false;
        //    }

        //    for (int i = 0; i < header.Length; i++)
        //    {
        //        if (buffer[i] != header[i])
        //        {
        //            return false;
        //        }
        //    }
        //    return true;
        //}

        //private string GetContentTypeFromFileName(string fileName)
        //{
        //    string extension = Path.GetExtension(fileName)?.ToLowerInvariant();  

        //    switch (extension)
        //    {
        //        case ".png": return "image/png";
        //        case ".jpg": return "image/jpeg";
        //        default: return "application/octet-stream";
        //    }
        //}
    }
}
