using System.ComponentModel.DataAnnotations;
using University.enums;

namespace University.DTO
{
    public class EntrantRegisterDTO
    {
        [Required]
        public string Name { get; set; }
        [EmailAddress, Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
        [Required]
        public DateOnly BirthDate { get; set; }
        [Required]
        public bool Gender { get; set; }
        [Required]
        public Citizenship Citizenship { get; set; }
        [Required, Phone]
        public string PhoneNumber { get; set; }
    }
}
