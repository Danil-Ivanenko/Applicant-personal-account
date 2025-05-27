using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLib;
using MyLib.Constants;
using MyLib.Data;
using MyLib.DTO;
using MyLib.enums;
using MyLib.Exceptions;
using MyLib.UniversalUsefulService;
using RabbitMQ.Client;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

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

        public  async Task<List<EntrantEducationProgram>> addProgram(Guid id, ClaimsPrincipal user, string token)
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

            if(!educationLevelMatches)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_CANT_ADD_THIS_PROGRAM);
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
                        priority = entrantPrograms.Count() +1,
                        EntranceStatus = EntranceStatus.Created
                    };
                    _context.EntrantPrograms.Add(newEntrantProgram);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ALREADY_HAVE_THIS_PROGRAM);
                }
                
            }
            else
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_HAVE_THE_MAXIMUM_NUMBER_OF_PROGRAMS);
            }
            var newEntrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(new Guid(userId));
            return newEntrantPrograms;



        }

        public async Task<List<EntrantEducationProgram>> entrantChangeProgramPriority(Guid id, int newPriority, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var changingProgram = await _usefulGeneralService.getEntrantEducationProgramByProgramAndEntrantId(id, new Guid(userId));
            var entrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(new Guid(userId));
            if( newPriority < 1 || entrantPrograms.Count() < newPriority)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.WRONG_PRIORITY);
            }
            var programWithNewPriorityForSwap = entrantPrograms.FirstOrDefault(el => el.priority == newPriority);
            if(programWithNewPriorityForSwap ==null){ throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.WRONG_PRIORITY);}
            
            programWithNewPriorityForSwap.priority = changingProgram.priority;
            changingProgram.priority = newPriority;
            await _context.SaveChangesAsync();

            var newEntrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(new Guid(userId));
            return newEntrantPrograms;
        }

        public async Task<List<EntrantEducationProgram>> entrantDeleteProgram(Guid id, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var deletingProgram = await _usefulGeneralService.getEntrantEducationProgramByProgramAndEntrantId(id, new Guid(userId));
            var entrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(new Guid(userId));
            var entrantProgramsWithoutDeletingProgram = entrantPrograms.Where(el => el.Id != id).OrderBy(el => el.priority).ToList();
            for(int i =0; i <entrantProgramsWithoutDeletingProgram.Count(); i++)
            {
                entrantProgramsWithoutDeletingProgram[i].priority = i+1;
            }
            _context.EntrantPrograms.Remove(deletingProgram);
            await _context.SaveChangesAsync();
            
            return entrantProgramsWithoutDeletingProgram;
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

        public async Task<bool> checkFaculty(Guid id)
        {
            var isExist = await _usefulGeneralService.checkFacultyIfExist(id);
            return isExist;
        }

        public async Task<ProgramPagedListModel> getPrograms( Guid? facultyId, int? educationLevelId,  string? educationForm,  string? language,  string? code, int page =1,
                int pageSize= 5)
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
        public async Task<EntrantEducationProgram> managerTakeEntrance(Guid programId, ClaimsPrincipal user) //? проверка на одинкаковые факлубтеты и Главного менеджера.
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var entrantProgram = await _usefulGeneralService.getEntrantEducationProgramById(programId);
            //var manager = await _usefulGeneralService.get
            if (entrantProgram.managerId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.ENTRANCE_ALREADY_HAS_MANAGER); }

            //if(entrantProgram.Program.Faculty.Id ==  )
            entrantProgram.managerId = new Guid(userId);
            await _context.SaveChangesAsync();
            return entrantProgram;
        }
        public async Task<EntrantEducationProgram> managerChangeEntranceStatus(Guid programId, EntranceStatus newEntranceStatus, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var entrantProgram = await _usefulGeneralService.getEntrantEducationProgramById(programId);
            if (entrantProgram.managerId != new Guid(userId)) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_THE_MANAGER_OF_THIS_ENTRANCE); }
            entrantProgram.EntranceStatus = newEntranceStatus;
            await _context.SaveChangesAsync();
            return entrantProgram;
        }

        public async Task<EntrantEducationProgram> managerRejectEntrance(Guid programId, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var entrantProgram = await _usefulGeneralService.getEntrantEducationProgramById(programId);
            if (entrantProgram.managerId != new Guid(userId)) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_THE_MANAGER_OF_THIS_ENTRANCE); }
            entrantProgram.managerId =null;
            await _context.SaveChangesAsync();
            return entrantProgram;
        }
        public async Task<bool> amIManagerOfStudent(Guid id, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var program = await _context.EntrantPrograms.FirstOrDefaultAsync(el => el.entrantId == id && el.managerId == new Guid(userId) );
            if (program != null) { return true; }
            return false;
        }

        public async Task DeleteManagerMention(Guid id)
        {
            var programsWithThisManager = await _context.EntrantPrograms
            .Where(el => el.managerId == id)
            .ToListAsync(); 

            foreach (var program in programsWithThisManager)
            {
                program.managerId = null; 
            }
            await _context.SaveChangesAsync();
        }
        public async Task TestSendMessage()
        {
            await _usefulGeneralService.TestSendMessage("danilddanil222@gmail.com", "NewTEST");
        }

        public async  Task<List<EntrantEducationProgram>> getEntrantPrograms(Guid entrantId)
        {
            var programs = await _usefulGeneralService.getEntrantEducationPrograms(entrantId);
            return programs;
        }
 

        public async Task<EntrancePagedListModel> getEntranceRequests(ClaimsPrincipal user, Guid? educationProgramId, List<Guid>? facultyIds , EntranceStatus? entranceStatus, bool? hasNoManager, bool? iAmManager, int page,
        int pageSize)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            IQueryable<EntrantEducationProgram> query = _context.EntrantPrograms
            .Include(el => el.Program)
            .ThenInclude(e => e.Faculty);
            if(educationProgramId != null)
            {
                query = query.Where(el => el.Program.Id == educationProgramId);
            }
            
            if (facultyIds != null)
            {
                query = query.Where(c => facultyIds.Contains(c.Program.Id));
            }
            if(entranceStatus != null)
            {
                query = query.Where(c => c.EntranceStatus == entranceStatus);
            }
            if(hasNoManager != null)
            {
                if(hasNoManager == true)
                {
                    query = query.Where(c => c.managerId == null);
                }
                else
                {
                    query = query.Where(c => c.managerId != null);
                }   
            }
            if(iAmManager !=null)
            {
                if (iAmManager == true)
                {
                    query = query.Where(c => c.managerId == new Guid(userId));
                }
                else
                {
                    query = query.Where(c => c.managerId != new Guid(userId));
                }
            }

            int totalCount = await query.CountAsync();

            query = query.Skip((page - 1) * pageSize)
                         .Take(pageSize);
            List<EntrantEducationProgram> programs = await query.ToListAsync();
            return new EntrancePagedListModel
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
