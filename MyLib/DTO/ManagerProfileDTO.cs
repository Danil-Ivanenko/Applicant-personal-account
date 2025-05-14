using MyLib.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MyLib.DTO
{
    public class ManagerProfileDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsMain { get; set; }
        public FacultyModel? Faculty { get; set; }
    }
}
