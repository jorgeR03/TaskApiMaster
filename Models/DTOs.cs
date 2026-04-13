namespace TaskApi.Models
{
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string   Token    { get; set; } = string.Empty;
        public string   Username { get; set; } = string.Empty;
        public DateTime Expires  { get; set; }
    }

    public class TaskRequest
    {
        public string Title { get; set; } = string.Empty;
    }
}
