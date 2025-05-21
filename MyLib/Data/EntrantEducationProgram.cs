using MyLib.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Data
{
    public class EntrantEducationProgram
    {
        public Guid Id { get; set; }
        public EducationProgramModel Program { get; set; }
        public Guid entrantId { get; set; }
        public Guid? managerId { get; set; }
        public int priority { get; set; }
        public EntranceStatus EntranceStatus { get; set; }
    }
}
