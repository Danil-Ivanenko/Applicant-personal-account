namespace University.Data
{
    public class RefreshTokenDB
    {
        public Guid Id { get; set; }
        public string Token { get; set; }
        public Guid UserID { get; set; }

    }
}
