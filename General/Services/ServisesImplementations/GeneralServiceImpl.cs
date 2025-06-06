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
using System.ComponentModel;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using MyLib.Extensions;
using System.Xml.Linq;
using System.Linq.Expressions;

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
            if (changingProgram.EntranceStatus == EntranceStatus.Closed) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_CANT_CHANGE_CLOSED_PROGRAM); }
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
        public async Task<List<EntrantEducationProgram>> ManagerChangeProgramPriority(Guid id, int newPriority, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var changingProgram = await _usefulGeneralService.getEntrantEducationProgramById(id);
            if (changingProgram.managerId != new Guid(userId) && !user.IsInRole("MainManager") && !user.IsInRole("Admin")) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_THE_MANAGER_OF_THIS_ENTRANCE); }
            var entrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(changingProgram.entrantId);
            if (newPriority < 1 || entrantPrograms.Count() < newPriority)
            {
                throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.WRONG_PRIORITY);
            }
            var programWithNewPriorityForSwap = entrantPrograms.FirstOrDefault(el => el.priority == newPriority);
            if (programWithNewPriorityForSwap == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.WRONG_PRIORITY); }

            programWithNewPriorityForSwap.priority = changingProgram.priority;
            changingProgram.priority = newPriority;
            await _context.SaveChangesAsync();

            var newEntrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(changingProgram.entrantId);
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
        public async Task<List<EntrantEducationProgram>> ManagerDeleteProgram(Guid id, ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var deletingProgram = await _usefulGeneralService.getEntrantEducationProgramById(id);
            if (deletingProgram.managerId != new Guid(userId) && !user.IsInRole("MainManager") && !user.IsInRole("Admin")) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_THE_MANAGER_OF_THIS_ENTRANCE); }
            var entrantPrograms = await _usefulGeneralService.getEntrantEducationPrograms(deletingProgram.entrantId);
            var entrantProgramsWithoutDeletingProgram = entrantPrograms.Where(el => el.Id != id).OrderBy(el => el.priority).ToList();
            for (int i = 0; i < entrantProgramsWithoutDeletingProgram.Count(); i++)
            {
                entrantProgramsWithoutDeletingProgram[i].priority = i + 1;
            }
            _context.EntrantPrograms.Remove(deletingProgram);
            await _context.SaveChangesAsync();

            return entrantProgramsWithoutDeletingProgram;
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
        public async Task<List<EducationDocumentTypeModel>> getDocTypes()
        {
            var docs = await _context.EducationDocumentTypeModels.Include(el => el.EducationLevel).ToListAsync();
            return docs; 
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
        public async Task<EntrantEducationProgram> managerTakeEntrance(Guid programId, ClaimsPrincipal user, string token) 
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var entrantProgram = await _usefulGeneralService.getEntrantEducationProgramById(programId);
            if (!user.IsInRole("MainManager"))
            {
                var managerFacultyId = await _usefulGeneralService.getManagerFaculyId(token);
                if (entrantProgram.Program.Faculty.Id != managerFacultyId) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_MANAGER_OF_THIS_FACULTY); }
            }
            if (entrantProgram.managerId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.ENTRANCE_ALREADY_HAS_MANAGER); }
            entrantProgram.managerId = new Guid(userId);
            await _context.SaveChangesAsync();
            return entrantProgram;
        }
        public async Task<EntrantEducationProgram> managerChangeEntranceStatus(Guid programId, EntranceStatus newEntranceStatus, ClaimsPrincipal user, string token)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var entrantProgram = await _usefulGeneralService.getEntrantEducationProgramById(programId);
            if (entrantProgram.managerId != new Guid(userId) && !user.IsInRole("MainManager") && !user.IsInRole("Admin") ) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_THE_MANAGER_OF_THIS_ENTRANCE); }
            entrantProgram.EntranceStatus = newEntranceStatus;
            await _context.SaveChangesAsync();
            await _usefulGeneralService.SendMessage( await _usefulGeneralService.GetEntrantName(entrantProgram.entrantId, token), "У вас изменили приоритет");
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
            await _usefulGeneralService.SendMessage("danilddanil222@gmail.com", "NewTEST");
        }

        public async  Task<List<EntrantEducationProgram>> getEntrantPrograms(Guid entrantId)
        {
            var programs = await _usefulGeneralService.getEntrantEducationPrograms(entrantId);
            return programs;
        }

        public async Task<List<EntrantEducationProgram>> entrantGetHisPrograms(ClaimsPrincipal user)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            var programs = await _usefulGeneralService.getEntrantEducationPrograms(new Guid(userId));
            return programs;
        }



        public async Task<EntrancePagedListModel> getEntranceRequests(ClaimsPrincipal user, Guid? educationProgramId, List<Guid>? facultyIds, EntranceStatus? entranceStatus, bool? hasNoManager, bool? iAmManager, int page,
        int pageSize)
        {
            var userId = UniversalUsefulService.GetUserIdFromClaimsPrincipal(user);
            IQueryable<EntrantEducationProgram> query = _context.EntrantPrograms
            .Include(el => el.Program)
            .ThenInclude(e => e.Faculty);
            if (educationProgramId != null)
            {
                query = query.Where(el => el.Program.Id == educationProgramId);
            }

            if (facultyIds?.Count()!= 0)
            {
                query = query.Where(c => facultyIds.Contains(c.Program.Faculty.Id));
            }
            if (entranceStatus != null)
            {
                query = query.Where(c => c.EntranceStatus == entranceStatus);
            }
            if (hasNoManager != null)
            {
                if (hasNoManager == true)
                {
                    query = query.Where(c => c.managerId == null);
                }
                else
                {
                    query = query.Where(c => c.managerId != null);
                }
            }
            if (iAmManager != null)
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


        public async Task<EntrantEducationProgram> mainManagerAppointToEntrance(Guid managerId, Guid programId, string token)
        {
            var entrantProgram = await _usefulGeneralService.getEntrantEducationProgramById(programId);
            var manager = await _usefulGeneralService.getManagerById(managerId, token);
            if (!manager.IsMain)
            {
                if (entrantProgram.Program.Faculty.Id != manager.FacultyId) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.YOU_ARE_NOT_MANAGER_OF_THIS_FACULTY); }
            }

            if (entrantProgram.managerId != null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.ENTRANCE_ALREADY_HAS_MANAGER); }
            entrantProgram.managerId = managerId;
            await _context.SaveChangesAsync();
            await _usefulGeneralService.SendMessage(await _usefulGeneralService.GetEntrantName(entrantProgram.entrantId, token), "Вам назначен менеджер");
            await _usefulGeneralService.SendMessage(manager.Email, "Ваc назначили менеджером");
            return entrantProgram;
        }

        public async Task postEducationLevels()
        {
            var importData = await _context.importData.FirstOrDefaultAsync(e => e.importType == ImportType.EdLevels);
            if (importData == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS); }
            importData.status = ImportStatus.Started;
            await _context.SaveChangesAsync();

            var levels = await _usefulGeneralService.getEducationLevelsFromDic();

            foreach(var level in levels)
            {
                var alreadyExistLevel = await _context.EducationLevelModels.FirstOrDefaultAsync(el => el.Id == level.id);
                if (alreadyExistLevel == null )
                {
                    EducationLevelModel levelModel = new EducationLevelModel
                    {
                        Id = level.id,
                        Name = level.name
                    };
                    _context.EducationLevelModels.Add(levelModel);
                }
                else
                {
                    alreadyExistLevel.Name = level.name;
                }
            }

            importData.status = ImportStatus.Finished;
            await _context.SaveChangesAsync();

        }
        
        public async Task postDocTypes()
        {
            var importdata = await _context.importData.FirstOrDefaultAsync(el => el.importType == ImportType.DocTypes);
            if (importdata == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS); }
            importdata.status = ImportStatus.Started;

            await _context.SaveChangesAsync();

            var docTypes = await _usefulGeneralService.getDocTypesFromDic();


            foreach (var docType in docTypes)
            {

                var alreadyExistDocType = await _context.EducationDocumentTypeModels
                .Include(el => el.EducationLevel)
                .Include(el => el.NextEducationLevels)
                .FirstOrDefaultAsync(el => el.Id == docType.Id);
                List<EducationLevelModel> nextLevels = new List<EducationLevelModel>();
                foreach (var nextLevel in docType.NextEducationLevels)
                {
                    var nextEducationLevel = await gedEdLevelByIdAndName(nextLevel.Id, nextLevel.Name, importdata);
                    nextLevels.Add(nextEducationLevel);
                }
                var EducationLevel = await gedEdLevelByIdAndName(docType.EducationLevel.Id, docType.EducationLevel.Name, importdata);
                if (alreadyExistDocType == null)
                {

                    EducationDocumentTypeModel typeModel = new EducationDocumentTypeModel
                    {
                        Id = docType.Id,
                        CreateTime = docType.CreateTime.ToUniversalTime(),
                        Name = docType.Name,
                        EducationLevel =  EducationLevel,
                        NextEducationLevels = nextLevels
                    };


                    _context.EducationDocumentTypeModels.Add(typeModel);
                }
                else
                {
                    alreadyExistDocType.CreateTime = docType.CreateTime.ToUniversalTime();
                    alreadyExistDocType.Name = docType.Name;
                    alreadyExistDocType.EducationLevel = EducationLevel;
                    alreadyExistDocType.NextEducationLevels = nextLevels;
                }

            }
            importdata.status = ImportStatus.Finished;


            await _context.SaveChangesAsync();


            

        }
        public async Task<List<FacultyModel>> getFaculties()
        {
            var faculties = await _context.Faculties.ToListAsync();
            return faculties;
        }
        public async Task postFaculties()
        {
            var importdata = await _context.importData.FirstOrDefaultAsync(el => el.importType == ImportType.Faculties);
            if (importdata == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS); }
            importdata.status = ImportStatus.Started;

            await _context.SaveChangesAsync();

            var faculties = await _usefulGeneralService.getFacultiesFromDic();
            
            
            foreach(var faculty in faculties)
            {
                    
                var alreadyExistFaculty = await _context.Faculties.FirstOrDefaultAsync(el => el.Id == faculty.Id);
                if (alreadyExistFaculty == null)
                {
                    faculty.CreateTime = faculty.CreateTime.ToUniversalTime();
                    _context.Faculties.Add(faculty);
                }
                else
                {
                    alreadyExistFaculty.Name = faculty.Name;
                    alreadyExistFaculty.CreateTime = faculty.CreateTime.ToUniversalTime(); 
                }

            }
            importdata.status = ImportStatus.Finished;


            await _context.SaveChangesAsync();
        }

        public async Task postPrograms()
        {
            var importData = await _context.importData.FirstOrDefaultAsync(e => e.importType == ImportType.Programs);
            if (importData == null) { throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.INVALID_CREDENTIALS); }
            importData.status = ImportStatus.Started;
            await _context.SaveChangesAsync();

            var programs = await _usefulGeneralService.getProgramsFromDic();
            
            foreach (var program in programs.Programs)
            {
                var alreadyExistProgram = await _context
                    .EducationProgramModels
                    .Include(el => el.Faculty)
                    .Include(el => el.EducationLevel)
                    .FirstOrDefaultAsync(el => el.Id == program.Id);
                var faculty = await getFacultyByIdAndName(program.Faculty.Id, program.Faculty.Name, importData);
                var edLevel = await gedEdLevelByIdAndName(program.EducationLevel.Id, program.EducationLevel.Name, importData);

                if (alreadyExistProgram == null)
                {
                    EducationProgramModel programModel = new EducationProgramModel
                    { 
                        Id = program.Id,
                        CreateTime = program.CreateTime.ToUniversalTime(),
                        Name = program.Name,
                        Code = program.Code,
                        Language = program.Language,
                        EducationForm = program.EducationForm,
                        Faculty = faculty,
                        EducationLevel = edLevel
                    };
                    _context.EducationProgramModels.Add(programModel);
                }
                else
                {
                    alreadyExistProgram.CreateTime = program.CreateTime.ToUniversalTime();
                    alreadyExistProgram.Name = program.Name;
                    alreadyExistProgram.Code = program.Code;
                    alreadyExistProgram.Language = program.Language;
                    alreadyExistProgram.EducationForm = program.EducationForm;
                    alreadyExistProgram.Faculty = faculty;
                    alreadyExistProgram.EducationLevel = edLevel;
                }
            }

            importData.status = ImportStatus.Finished;
            await _context.SaveChangesAsync();

        }
        public async Task<ImportStatusDTO>  getImportStatuses()
        {
            var statuses = await _context.importData.ToListAsync();
            var importStatusDTO = new ImportStatusDTO
            {
                edLevelStatus = statuses.FirstOrDefault(i => i.importType == ImportType.EdLevels)?.status ?? ImportStatus.NotHappen,
                facultiesStatus = statuses.FirstOrDefault(i => i.importType == ImportType.Faculties)?.status ?? ImportStatus.NotHappen,
                docTypesStatus = statuses.FirstOrDefault(i => i.importType == ImportType.DocTypes)?.status ?? ImportStatus.NotHappen,
                programsStatus = statuses.FirstOrDefault(i => i.importType == ImportType.Programs)?.status ?? ImportStatus.NotHappen
            };

            return importStatusDTO;

        }

        private async Task<EducationLevelModel> gedEdLevelByIdAndName(int id, string names, ImportData importData)
        {
            var EducationLevel = await _context.EducationLevelModels.FirstOrDefaultAsync(el => el.Id == id && el.Name == names);
            if(EducationLevel != null)
            {
                return EducationLevel;
            }
            importData.status = ImportStatus.Failed;
            await _context.SaveChangesAsync();
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.IMPORT_ED_LEVELS_FIRST); 
        }
        private async Task<FacultyModel> getFacultyByIdAndName(Guid id, string name, ImportData importData)
        {
            var faculty = await _context.Faculties.FirstOrDefaultAsync(el => el.Id == id && el.Name == name);
            if (faculty != null )
            {
                return faculty;
            }
            importData.status = ImportStatus.Failed;
            await _context.SaveChangesAsync();
            throw new CredentialsException(ErrorTitles.CREDENTIALS, ErrorMessages.IMPORT_FACULTIES_FIRST);
        }
    }
}
