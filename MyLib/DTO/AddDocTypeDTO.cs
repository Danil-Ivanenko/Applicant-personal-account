using MyLib.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.DTO
{
    public class AddDocTypeDTO
    {
        public string name { get; set; }
        public EducationLevelModel educationLevel { get; set; }
        public List<EducationLevelModel> nextEducationLevels { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
