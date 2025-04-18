using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Data
{
    public class EducationDocumentDB
    {
        public Guid UserId { get; set; }
        public EducationDocumentTypeModel EducationDocument { get; set; }
    }
}
