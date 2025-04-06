
using System.ComponentModel.DataAnnotations;

using University.enums;

namespace MyLib.DTO
{
    public class EntrantProfileChangeDTO
    {
        public string? Name { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Password { get; set; }
        public DateOnly? BirthDate { get; set; }
        public bool? Gender { get; set; }
        public Citizenship? Citizenship { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
    }
}
