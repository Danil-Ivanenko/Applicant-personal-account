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
        public EducationDocumentTypeModel EducationDocumentType{ get; set; }
        //public Guid? FileId { get; set; }
    }
} 
