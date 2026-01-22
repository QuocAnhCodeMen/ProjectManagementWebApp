using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectManage.Application.DTOs
{


    public class UserLoginDto
    {
        [Required(ErrorMessage ="Username Not Empty")]
        public string? UserName { get; set; }
        [Required(ErrorMessage = "Password Not Empty")]
        public string? Password {  get; set; }
 
    }
    public class UserLoginResultDto
    {
        public  int ? Id { get; set; }
        public string ? UserName { get; set; }
        public List<RoleDto>? Roles { get; set; }
        public string ? Token { get; set; }
    }
    public class UserListDto
    {
        public int Id { get; set; }

        public string UserName { get; set; } = null!;
        public string? Email { get; set; }
        public bool? IsActive { get; set; }
    }
    public class UserCreateDto
    {
       

        public string UserName { get; set; } = null!;

        public string? FullName { get; set; }

        public string? Position { get; set; }
        public string? Email { get; set; }
        public bool? IsActive { get; set; }

    }
    public class UserUpdateDto {
        public string UserName { get; set; } = null!;

        public string? FullName { get; set; }

        
        public string? Email { get; set; }
        public string? UpdatePassword { set; get; }
        public string? Position { get; set; }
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
}
