using System.ComponentModel.DataAnnotations;

namespace WebServer.MainApp.DTOs
{
    public class UserLoginDto
    {
        [Required(ErrorMessage ="UserName not Empty")]
        public  string? Username { get; set; }
        [Required(ErrorMessage = "Password not Empty")]
        public  string? Password { get; set; }
    }
    public class UserLoginResultDto
    {
        public int? Id { get; set; }
        public string? UserName { get; set; }
        public List<RoleDto>? Roles { get; set; }
        public string? Token { get; set; }
    }
}
