using MyLib.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.DTO
{
    public class ImportStatusDTO
    {
        public ImportStatus edLevelStatus { get; set; }
        public ImportStatus facultiesStatus { get; set; }
        public ImportStatus docTypesStatus { get; set; }
        public ImportStatus programsStatus { get; set; }


    }
}
