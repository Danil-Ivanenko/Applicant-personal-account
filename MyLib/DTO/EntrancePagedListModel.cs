using MyLib.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.DTO
{
    public class EntrancePagedListModel
    {
        public List<EntrantEducationProgram> Programs { get; set; }

        public PageInfoModel Pagination { get; set; }
    }
}
