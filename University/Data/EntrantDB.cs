using University.enums;

namespace University.Data
{
    public class EntrantDB
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateOnly BirthDate { get; set; }
        public bool Gender { get; set; }
        public Citizenship Citizenship { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? EducationDocument { get; set; }
        public Guid? Passport { get; set; }
    }
}
