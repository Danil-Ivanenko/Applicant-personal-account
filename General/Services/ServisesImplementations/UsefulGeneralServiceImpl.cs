
using Microsoft.EntityFrameworkCore;
using MyLib.Constants;
using MyLib.Data;
using MyLib.Data.Short;
using MyLib.Exceptions;
using System.Net.Http.Headers;

using System.Text.Json;
using RabbitMQ.Client;
using System.Text;

using MyLib;
using MyLib.DTO;
namespace General.Services.ServisesImplementations
{
    public class UsefulGeneralServiceImpl : IUsefulGeneralService
    {
        private readonly DataContext _context;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public UsefulGeneralServiceImpl(DataContext context, HttpClient httpClient, IConfiguration configuration)
        {
            _context = context;
            _httpClient = httpClient;
            _configuration = configuration;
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
        public async Task<bool> checkFacultyIfExist(Guid id)
        {
            var faculty = await _context.Faculties.FirstOrDefaultAsync(el => el.Id == id);
            if (faculty != null)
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
        public async Task<EntrantEducationProgram> getEntrantEducationProgramByProgramAndEntrantId(Guid programId, Guid entrantId)
        {
            var entrantProgram = await _context.EntrantPrograms.Include(el => el.Program).FirstOrDefaultAsync(el => el.Id == programId && el.entrantId == entrantId);
            if(entrantProgram == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
            }
            return entrantProgram;
        }

        public async Task<EntrantEducationProgram> getEntrantEducationProgramById(Guid programId)
        {
            var entrantProgram = await _context.EntrantPrograms.Include(el => el.Program).ThenInclude(e => e.Faculty).FirstOrDefaultAsync(el => el.Id == programId);
            if (entrantProgram == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
            }
            return entrantProgram;
        }
        public async Task<Guid?> getEdDocId(string? token)
        {
            //try
            //{
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                         _configuration["ApiDocumentsBaseUrl"] + "Documents/entrant-get-education-doc"))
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
                    return data.EducationDocumentTypeModelId;
                }
            //}
            //catch (HttpRequestException ex)
            //{
            //    return null;
            //}
        }
        public async Task<Guid?> getManagerFaculyId(string? token)
        {

            using (var request = new HttpRequestMessage(HttpMethod.Get,
                    _configuration["ApiAuthBaseUrl"] + "user/my-manager-profile"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                ManagerProfileDTO? data = JsonSerializer.Deserialize<ManagerProfileDTO>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null)
                {
                    return null;
                }
                return data.FacultyId;
            }

        }
        public async Task<ManagerProfileDTO> getManagerById(Guid id,string? token)
        {

            using (var request = new HttpRequestMessage(HttpMethod.Get,
                    _configuration["ApiAuthBaseUrl"] + "user/get-managers"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                List<ManagerProfileDTO>? data = JsonSerializer.Deserialize<List<ManagerProfileDTO>>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                ManagerProfileDTO manager = data.FirstOrDefault(m => m.Id == id);
                if (manager == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND); }
                return manager;
            }

        }
        public async Task SendMessage(string toEmail, string bodyText)
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(queue: "EmailSender", durable: false, exclusive: false, autoDelete: false,
                arguments: null);
            
            var MessageRabbitMQ = new MessageRabbitMQ
            {
                to = toEmail,
                body = bodyText

            };
            var jsonString = JsonSerializer.Serialize(MessageRabbitMQ);
            var body = Encoding.UTF8.GetBytes(jsonString);


            await channel.BasicPublishAsync(exchange: string.Empty, routingKey: "EmailSender", body: body);
        }

        public async Task<string> GetEntrantName(Guid id, string? token)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get,
                    _configuration["ApiAuthBaseUrl"] + $"user/manager-get-entrant-profile/{id}"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                EntrantProfileDTO? data = JsonSerializer.Deserialize<EntrantProfileDTO>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null)
                {
                    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorTitles.CREDENTIALS);
                }
                return data.Email;
            }
        }

        public async Task<List<EducationLevelDTO>> getEducationLevelsFromDic()
        {
   
            using (var request = new HttpRequestMessage(HttpMethod.Get,
                    _configuration["ApiDictionaryBaseUrl"] + "dictionary/education_levels"))
            {
                
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _configuration["DictionaryPassword"]);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                List<EducationLevelDTO>? data = JsonSerializer.Deserialize<List<EducationLevelDTO>>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null)
                {
                    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
                }
                return data;
            }

        }


        public async Task<List<EducationDocumentTypeModelDTO>> getDocTypesFromDic()
        {

            using (var request = new HttpRequestMessage(HttpMethod.Get,
                      _configuration["ApiDictionaryBaseUrl"] + "dictionary/document_types"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _configuration["DictionaryPassword"]);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                List<EducationDocumentTypeModelDTO>? data = JsonSerializer.Deserialize<List<EducationDocumentTypeModelDTO>>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null)
                {
                    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
                }
                return data;
            }

        }

        public async Task<List<FacultyModel>> getFacultiesFromDic()
        {

            using (var request = new HttpRequestMessage(HttpMethod.Get,
                      _configuration["ApiDictionaryBaseUrl"] + "dictionary/faculties"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _configuration["DictionaryPassword"]);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                List<FacultyModel>? data = JsonSerializer.Deserialize<List<FacultyModel>>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null)
                {
                    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
                }
                return data;
            }

        }


        public async Task<ProgramPagedListModel> getProgramsFromDic()
        {

            using (var request = new HttpRequestMessage(HttpMethod.Get,
                     _configuration["ApiDictionaryBaseUrl"] + "dictionary/programs?page=1&size=1000000000"))
            {

                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _configuration["DictionaryPassword"]);

                var response = await _httpClient.SendAsync(request);

                string responseBody = await response.Content.ReadAsStringAsync();
                ProgramPagedListModel? data = JsonSerializer.Deserialize<ProgramPagedListModel>(responseBody, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data == null)
                {
                    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS);
                }
                return data;
            }

        }
    }
}
