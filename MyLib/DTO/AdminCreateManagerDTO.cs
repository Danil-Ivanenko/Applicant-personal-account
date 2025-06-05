using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyLib.DTO
{
    public class AdminCreateManagerDTO
    {
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(5)]
        public string Password { get; set; }
        public bool IsMain { get; set; }
        public Guid? FacultyId { get; set; }
    }
}
