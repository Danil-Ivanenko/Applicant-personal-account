using MyLib.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyLib.DTO
{
    public class EntrantProfileChangeByManagerDTO
    {
        public string? Name { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public DateOnly? BirthDate { get; set; }
        public bool? Gender { get; set; }
        public Citizenship? Citizenship { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
    }
}
