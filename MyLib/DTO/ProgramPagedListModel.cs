using MyLib.Data;


namespace MyLib.DTO
{
    public class ProgramPagedListModel
    {
        public List<EducationProgramModel> Programs { get; set; }

        public PageInfoModel Pagination { get; set; }
    }
}
