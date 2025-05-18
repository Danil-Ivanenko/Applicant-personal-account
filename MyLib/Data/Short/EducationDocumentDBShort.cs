using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Data.Short
{


    public class EducationDocumentDBShort
    {
        public Guid UserId { get; set; }
        //public EducationDocumentTypeModel EducationDocumentType { get; set; }
        public Guid EducationDocumentTypeModelId  { get; set; }
        public Guid? FileId { get; set; }
    }
}
