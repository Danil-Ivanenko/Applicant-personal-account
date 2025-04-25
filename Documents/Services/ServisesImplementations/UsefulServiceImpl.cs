using Microsoft.EntityFrameworkCore;
using MyLib.Data;
using System.Security.Claims;
using University.Constants;
using University.Exceptions;

namespace Documents.Services.ServisesImplementations
{
    public class UsefulServiceImpl : IUsefulService
    {
        private readonly DataContext _context;

        public UsefulServiceImpl(DataContext context)
        {
            _context = context;

        }
        public string GetUserIdFromClaimsPrincipal(ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                throw new UnauthorizedAccessException();
            return userId;
        }
        public async Task<bool> CheckPassportIfExisted(Guid userId)
        {
            var foundPassport = await _context.Passports.FirstOrDefaultAsync(e => e.UserId == userId);
            if (foundPassport != null)
            {
                return true;
            }
            return false;
        }
        public async Task<bool> CheckEducationDocIfExisted(Guid userId)
        {
            var foundDoc = await _context.EducationDocuments.FirstOrDefaultAsync(e => e.UserId == userId);
            if (foundDoc != null)
            {
                return true;
            }
            return false;
        }

        public async Task<PassportDB> GetPassportByUserId(Guid userId)
        {
            var foundPassport = await _context.Passports.FirstOrDefaultAsync(e => e.UserId == userId);
            if (foundPassport != null)
            {
                return foundPassport;
            }
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.PASSPORT_DOES_NOT_EXIST);
        }

        public async Task<EducationDocumentDB> GetEducationDocByUserId(Guid userId)
        {
            var educationDoc = await _context.EducationDocuments.FirstOrDefaultAsync(d => d.UserId == userId);
            if (educationDoc == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_DOES_NOT_EXIST);
            }
            return educationDoc;
        }
        public async Task<EducationDocumentTypeModel> GetEducationDocType(Guid id)
        {
            var educationDocType = await _context.EducationDocumentTypeModels.FirstOrDefaultAsync(d => d.Id == id);
            if (educationDocType == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EDUCATION_DOCUMENT_DOES_NOT_EXIST); }
            return educationDocType;

        }
        public async Task<(byte[]? Content, string ContentType, string FileName)> GetFileToAPI(Guid? fileId)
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
            return (await System.IO.File.ReadAllBytesAsync(filePath), GetContentTypeFromFileName(fileDB.Name), fileDB.Name);
        }

        public async Task DeleteFile(Guid? fileId)
        {
            var fileDB = await _context.Files.FindAsync(fileId);
            if (fileDB == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
            }
            File.Delete(fileDB.Path);
            _context.Files.Remove(fileDB);
            await _context.SaveChangesAsync();
        }
        public bool IsValidImageHeader(IFormFile file)
        {
            using (var stream = file.OpenReadStream())
            {

                var pngHeader = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
                var jpgHeader = new byte[] { 0xFF, 0xD8, 0xFF };


                byte[] buffer = new byte[8];

                stream.Read(buffer, 0, buffer.Length);


                if (StartsWith(buffer, pngHeader))
                {
                    return true;
                }

                if (StartsWith(buffer, jpgHeader))
                {
                    return true;
                }

                return false;
            }
        }

        public bool StartsWith(byte[] buffer, byte[] header)
        {
            if (buffer.Length < header.Length)
            {
                return false;
            }

            for (int i = 0; i < header.Length; i++)
            {
                if (buffer[i] != header[i])
                {
                    return false;
                }
            }
            return true;
        }

        public string GetContentTypeFromFileName(string fileName)
        {
            string extension = Path.GetExtension(fileName)?.ToLowerInvariant();

            switch (extension)
            {
                case ".png": return "image/png";
                case ".jpg": return "image/jpeg";
                default: return "application/octet-stream";
            }
        }

    }
}
