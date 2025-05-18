using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLib.Constants;
using MyLib.Data;
using MyLib.DTO;
using MyLib.Exceptions;
using MyLib.UniversalUsefulService;
using System.Security.Claims;

namespace General.Services.ServisesImplementations
{
    public class GeneralServiceImpl : IGeneralService
    {
        private readonly DataContext _context;
        private readonly IUsefulGeneralService _usefulGeneralService;
        private readonly int _maxSelectedPrograms;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        public GeneralServiceImpl(DataContext context, IUsefulGeneralService usefulGeneralService, IConfiguration configuration, HttpClient httpClient)
        {
            _context = context;
            _usefulGeneralService = usefulGeneralService;
            _configuration = configuration;
            _maxSelectedPrograms = _configuration.GetValue<int>("MaxSelectedPrograms");
            _httpClient = httpClient;
        }

        public  async Task<List<EntrantEducationProgram>> addProgram(Guid id, ClaimsPrincipal user, string token)//? провеить nextEducationLevels 
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var wishfulProgram = await _usefulGeneralService.getProgram(id);
            var entrantEdDocId = await _usefulGeneralService.getEdDocId(token);
            if(entrantEdDocId == null)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_NEED_AN_EDUCATION_DOCUMENT);
            }
            var entrantEdDoc = await _usefulGeneralService.getEdDocTypeById((Guid)entrantEdDocId);
            bool educationLevelMatches = false;    
            if (entrantEdDoc.NextEducationLevels != null)
            {
                educationLevelMatches = entrantEdDoc.NextEducationLevels.Any(level => level.Id == wishfulProgram.EducationLevel.Id);
            }
            if (!educationLevelMatches && entrantEdDoc.EducationLevel != null)
            {
                educationLevelMatches = entrantEdDoc.EducationLevel.Id == wishfulProgram.EducationLevel.Id;
            }


            var entrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(new Guid(userId));
            if (entrantPrograms.Count() < _maxSelectedPrograms)
            {
                bool alreadySelected = entrantPrograms.Any(ep => ep.Program.Id == wishfulProgram.Id);
                if(!alreadySelected)
                {
                    var newEntrantProgram = new EntrantEducationProgram 
                    { 
                        Id = Guid.NewGuid(),
                        Program = wishfulProgram,
                        entrantId = new Guid(userId),
                        priority = entrantPrograms.Count() +1
                    };
                    _context.EntrantPrograms.Add(newEntrantProgram);
                    await _context.SaveChangesAsync();
                }

            }
            return entrantPrograms;



        }
        public async Task AddDocTypes(EducationDocumentTypeModel add)
        {
            _context.EducationDocumentTypeModels.Add(add);
            await _context.SaveChangesAsync();
        }
        public async Task<EducationDocumentTypeModel> getEdDocType(Guid id)
        {
            var edDocType = await _usefulGeneralService.getEdDocTypeById(id);
            return edDocType;
        }
        public async Task<bool> checkEdDocType(Guid id)
        {
            var edDocType = await _usefulGeneralService.checkEdDocIfExist(id);
            return edDocType;
        }

        public async Task<ProgramPagedListModel> getPrograms( Guid? facultyId, int? educationLevelId,  string? educationForm,  string? language,  string? code, int page,
                int pageSize)
        {
            IQueryable<EducationProgramModel> query = _context.EducationProgramModels
            .Include(el => el.Faculty)
            .Include(el => el.EducationLevel);
            if (facultyId != null)
            {
                query = query.Where(el => el.Faculty.Id == facultyId);
            }
            if(educationLevelId != null)
            {
                query = query.Where(el => el.EducationLevel.Id == educationLevelId);
            }
            if(educationForm != null)
            {
                query = query.Where(el => el.EducationForm.ToUpper().Contains(educationForm.ToUpper()));
            }
            if(language != null)
            {
                query = query.Where(el => el.Language.ToUpper().Contains(language.ToUpper()));
            }
            if(code != null)
            {
                query = query.Where(el => el.Code.ToUpper().Contains(code.ToUpper()));
            }
            int totalCount = await query.CountAsync();
            
            query = query.Skip((page - 1) * pageSize)
                         .Take(pageSize);
            List<EducationProgramModel> programs = await query.ToListAsync();
            return new ProgramPagedListModel
            {
                Programs = programs,
                Pagination = new PageInfoModel
                {
                    Size = pageSize,
                    Count = (int)Math.Ceiling((decimal)totalCount / pageSize),
                    Current = page
                }
            };

        } 
    }
}
