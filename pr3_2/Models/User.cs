namespace pr3_2.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public int PositionId { get; set; }
        public string PositionName { get; set; }
        public string Email { get; set; }

        public string FullName
        {
            get
            {
                return $"{LastName} {FirstName} {MiddleName}".Trim();
            }
        }
    }
}
