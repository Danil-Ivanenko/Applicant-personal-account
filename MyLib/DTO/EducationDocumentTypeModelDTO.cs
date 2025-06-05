using MyLib.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.DTO
{

    public class EducationDocumentTypeModelDTO
    {
        public Guid Id { get; set; }
        public DateTime CreateTime { get; set; }
        public string Name { get; set; }
        public EducationLevelModelDTO EducationLevel { get; set; }
        public List<EducationLevelModelDTO>? NextEducationLevels { get; set; }
    }
}
