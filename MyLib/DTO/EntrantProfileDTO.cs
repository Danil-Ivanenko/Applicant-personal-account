using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.enums;

namespace MyLib.DTO
{
    public class EntrantProfileDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateOnly BirthDate { get; set; }
        public bool Gender { get; set; }
        public Citizenship Citizenship { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? EducationDocument { get; set; }
        public Guid? Passport { get; set; }
    }
}
