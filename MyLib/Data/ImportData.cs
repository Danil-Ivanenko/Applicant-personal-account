using MyLib.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Data
{
    public class ImportData
    {
        [Key]
        public ImportType importType { get; set; }
        public ImportStatus status { get; set; }
    }
}
