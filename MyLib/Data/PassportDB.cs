using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.Data
{
    public class PassportDB
    {
        public Guid UserId { get; set; }
        public int Number { get; set; }
        public DateOnly BirthDate { get; set; }
        public string IssuedByWhom { get; set; }
        public DateOnly WhenIssued { get; set; }
        public Guid? FileId { get; set; }
    }
}
