
using Microsoft.EntityFrameworkCore;
using MyLib.Constants;
using MyLib.Data;
using MyLib.Data.Short;
using MyLib.DTO;
using MyLib.Exceptions;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;
using University;

using University.Services;

namespace Auth.Services.ServisesImplementations
{
    public class UsefulAuthServiceImpl : IUsefulAuthService
    {
        private readonly DataContext _context;

        private readonly HttpClient _httpClient;

        public UsefulAuthServiceImpl(DataContext context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }
        public async Task CheckEmailIfUsed(string email)
        {
            var foundEntrantByEmail = await _context.Entrants.FirstOrDefaultAsync(u => u.Email == email);
            var foundMangerByEmail = await _context.Managers.FirstOrDefaultAsync(u => u.Email == email);

            if (foundEntrantByEmail != null || foundMangerByEmail != null)
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.EMAIL_IS_ALREADY_USED);
        }

        public async Task<Guid?> getEdDocId(Guid? userId,string? token)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                        userId == null ? "https://localhost:7039/Documents/entrant-get-education-doc"
                        : $"https://localhost:7039/Documents/manager-get-education-doc/{userId}"))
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
            }
            catch (HttpRequestException ex) 
            {
                return null;
            }
        }

        public async Task<EntrantDB> getEntrantById(Guid id)
        {
            var foundEntrant = await _context.Entrants.FirstOrDefaultAsync(e => e.Id == id);

            if (foundEntrant != null)
            {
                return foundEntrant;
            }
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.USER_DOES_NOT_EXIST);
        }
        public async Task<ManagerProfileDB> getManagerProfile(Guid id)
        {
            var foundManager = await _context.Managers.FirstOrDefaultAsync(e => e.Id == id);
            if (foundManager != null)
            {
                return foundManager;
            }
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.USER_DOES_NOT_EXIST);
        }
        public async Task<Guid?> getPassportId(Guid? userId, string? token)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                userId == null ? "https://localhost:7039/Documents/entrant-get-passport"
                : $"https://localhost:7039/Documents/manager-get-passport-doc/{userId}"))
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
                        return null;
                    }
                    return data.UserId;
                }
            }
            catch (HttpRequestException ex) 
            {
                return null; 
            }
        }

        public async Task CheckFacultyId(Guid id)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://localhost:7035/General/check-faculty/{id}"))
                {


                    var response = await _httpClient.SendAsync(request);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    bool data = JsonSerializer.Deserialize<bool>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    if (!data)
                    {
                        throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.KEY_NOT_FOUND);
                    }
                }
            }
            catch
            {
                throw new CredentialsException(ErrorTitles.SERVER_ERROR, ErrorTitles.SERVER_ERROR);
            }
        }


        public async Task CheckManagerStudentPair(Guid id, string? token)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://localhost:7035/General/check-manager-entrant-pair/{id}"))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var response = await _httpClient.SendAsync(request);

                    string responseBody = await response.Content.ReadAsStringAsync();
                    bool data = JsonSerializer.Deserialize<bool>(responseBody, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    if (!data)
                    {
                        throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_THE_MANAGER_OF_THIS_STUDENT);
                    }
                }
            }
            catch
            {
                throw new CredentialsException(ErrorTitles.SERVER_ERROR, ErrorTitles.SERVER_ERROR);
            }
        }

        public async Task DeleteManagerMentions(Guid id, string? token)
        {
            try
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://localhost:7035/General/delete-manager-mentoin/{id}"))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var response = await _httpClient.SendAsync(request);
                    string responseBody = await response.Content.ReadAsStringAsync();
                }
            }
            catch
            {
                throw new CredentialsException(ErrorTitles.SERVER_ERROR, ErrorTitles.SERVER_ERROR);
            }
        }

    }
}
