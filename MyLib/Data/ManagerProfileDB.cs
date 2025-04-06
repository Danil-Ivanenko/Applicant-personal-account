namespace University.Data
{
    public class ManagerProfileDB
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsMain { get; set; }
        public FacultyModel? Faculty { get; set; }
    }
}
