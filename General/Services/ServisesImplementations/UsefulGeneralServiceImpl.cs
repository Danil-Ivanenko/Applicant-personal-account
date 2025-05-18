
using Microsoft.EntityFrameworkCore;
using MyLib.Constants;
using MyLib.Data;
using MyLib.Data.Short;
using MyLib.Exceptions;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text.Json;

namespace General.Services.ServisesImplementations
{
    public class UsefulGeneralServiceImpl : IUsefulGeneralService
    {
        private readonly DataContext _context;
        private readonly HttpClient _httpClient;

        public UsefulGeneralServiceImpl(DataContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<EducationDocumentTypeModel> getEdDocTypeById(Guid id)
        {
            var edDocType = await _context.EducationDocumentTypeModels
            .Include(el => el.EducationLevel)    
            .Include(el => el.NextEducationLevels)
            .FirstOrDefaultAsync(el => el.Id == id);
            if(edDocType != null)
            {
                return edDocType;
            }
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
        }
        public async Task<bool> checkEdDocIfExist(Guid id)
        {
            var edDocType = await _context.EducationDocumentTypeModels.FirstOrDefaultAsync(el => el.Id == id);
            if (edDocType != null)
            {
                return true;
            }
            return false;
        }


        public async Task<EducationProgramModel> getProgram(Guid id)
        {
            var program = await _context.EducationProgramModels
            .Include(el => el.Faculty)
            .Include(el => el.EducationLevel)
            .FirstOrDefaultAsync(el => el.Id == id);
            if (program != null)
            {
                return program;
            }
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
        }

        public async Task<List<EntrantEducationProgram>> getEntrantEducationPrograms(Guid entrantId)
        {
            var entrantPrograms = await _context.EntrantPrograms.Where(el => el.entrantId == entrantId).Include(el => el.Program).ToListAsync();
            return entrantPrograms;
        }

        public async Task<Guid?> getEdDocId(string? token)
        {
            //try
            //{
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                         "https://localhost:7039/Documents/entrant-get-education-doc"))
                {

                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var response = await _httpClient.SendAsync(request);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    EducationDocumentDBShort? data = JsonSerializer.Deserialize<EducationDocumentDBShort>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    if (data == null || data.UserId == Guid.Empty)
                    {
                        return null;
                    }
                    return data.UserId;
                }
            //}
            //catch (HttpRequestException ex)
            //{
            //    return null;
            //}
        }
    }
}
