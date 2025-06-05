using MyLib.Data;
using MyLib.DTO;


namespace MyLib.Extensions
{
    public static class DTOConverter
    {
        public static EntrantProfileDTO ToEntrantProfileDTO(this EntrantDB profile, Guid? EdDoc, Guid? Passport )
        {
            return new EntrantProfileDTO
            {
                Id = profile.Id,
                Name = profile.Name,
                Email = profile.Email,
                BirthDate = profile.BirthDate,
                Gender = profile.Gender,
                Citizenship = profile.Citizenship,
                PhoneNumber = profile.PhoneNumber,
                EducationDocument = EdDoc,
                Passport = Passport

            };
        }

        public static ManagerProfileDTO ToManagerProfileDTO(this ManagerProfileDB profile)
        {
            return new ManagerProfileDTO
            {
                Id = profile.Id,
                Name = profile.Name,
                Email = profile.Email,
                IsMain = profile.IsMain,
                FacultyId =  profile.FacultyId
            };
        }


    }

}
