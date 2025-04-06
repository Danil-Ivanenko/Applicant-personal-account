using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using University.enums;

namespace MyLib.DTO
{
    public class EntrantProfileChangeByManagerDTO
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public DateOnly? BirthDate { get; set; }
        public bool? Gender { get; set; }
        public Citizenship? Citizenship { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
