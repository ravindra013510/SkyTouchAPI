namespace SkyTouchApi.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Password { get; set; }
        public int IdRole { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public int IsActive { get; set; }
    }
}
