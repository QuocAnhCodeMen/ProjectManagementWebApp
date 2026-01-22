namespace WebServer.MainApp.DTOs
{

    public class UserSummaryDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string? Status { get; set; }

    }
    public class UserDetailDto
    {
        public string UserName { get; set; } = null!;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Position { get; set; }
        public List<ProjectSmallDetailDto>? Projects { get; set; }
        public List<RoleDto>? Roles { get; set; }
    }
    public class UserListDto
    {
        public int Id { get; set; }

        public string UserName { get; set; } = null!;
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
    }
    public class UserAccountDto
    {
        public string UserName { get; set; } = null!;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? UpdatePassword { get; set; }
        public string? Position { get; set; }
        public List<RoleDto>? Roles { set; get; }
        public List<ProjectSmallDetailDto>? Projects { get; set; }
    }
    public class UserCreateDto
    {
        public string UserName { get; set; } = null!;

        public string? FullName { get; set; }

        public string? Position { get; set; }
        public string? Email { get; set; }
        public bool? IsActive { get; set; }

    }
    public class UserUpdateDto
    {
        public string UserName { get; set; } = null!;

        public string? FullName { get; set; }


        public string? Email { get; set; }
        public string? UpdatePassword { set; get; }
        public string? Position { get; set; }
    }
    public class LeaderViewModel
    {
        public int Id { set; get; }
        public string? Name { set; get; }
    }

}
