using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using ProjectManage.Application.Interfaces;
using ProjectManage.Domain.Entities;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManage.Infrastructure.Services
{
    public class JwtAuthService : IJwtAuthService
    {
        private readonly string? _key;
        private readonly string? _issuer;
        private readonly string? _audience;
        private readonly ProjectDbContext _context;
        private readonly ILogger<JwtAuthService> _logger;
        public JwtAuthService(IConfiguration Configuration, 
            ProjectDbContext db,
            ILogger<JwtAuthService> logger)
        {
            // Iconfiguration Configuration dùng để lấy cấu hình từ appsetting.json
            _key = Configuration["jwt:Serect-Key"]; // lấy từ appsetting.json
            _issuer = Configuration["jwt:Issuer"];
            _audience = Configuration["jwt:Audience"];
            _context = db;
            _logger = logger;
        }

        public string? GenerateToken(User user)
        {
            // Khóa bí mật để ký token
            if(_key is null)
            {
                _logger.LogError("_key is null");
                return null;
            }
            if(user.Email is null)
            {
                _logger.LogError("Email is null");
                return null;
            }
            var key = Encoding.ASCII.GetBytes(_key);
            // Tạo danh sách các claims cho token
            var claims = new List<Claim>
        {
            // Claim mặc định cho Role
            // user nam , email , role
            new Claim(ClaimTypes.Name, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),   // Subject của token
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Unique ID của token
            new Claim(
                    JwtRegisteredClaimNames.Iat,
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                    ClaimValueTypes.Integer64
                ) // Thời gian tạo token
        };
            // lay role cua user UserRole  , lay ra nhung dòng có userid= userlogin.id
            
            var userRoles = user.Roles.ToList();
            // Thêm claims cho từng role của user
            foreach (var role in userRoles)// duyệt qua từng role
            {
                claims.Add(new Claim(ClaimTypes.Role,role.Name)); // thêm claim Role
            }


            // Tạo khóa bí mật để ký token
            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature
            );
            // Thiết lập thông tin cho token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(20), // Token hết hạn sau 1 giờ
                SigningCredentials = credentials,
                Issuer = _issuer,                 // Thêm Issuer vào token
                Audience = _audience,              // Thêm Audience vào token
            };
            // Tạo token bằng JwtSecurityTokenHandler
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            // Trả về chuỗi token đã mã hóa
            return tokenHandler.WriteToken(token);
        }

        public string DecodePayloadToken(string token)
        {
            try
            {
                // Kiểm tra token có null hoặc rỗng không
                if (string.IsNullOrEmpty(token))
                {
                    throw new ArgumentException("Token không được để trống", nameof(token));
                }

                // Tạo handler và đọc token
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                // Lấy username từ claims (thường nằm trong claim "sub" hoặc "name")
                var usernameClaim = jwtToken.Claims.FirstOrDefault(x => x.Type == "Username"); // Common in some identity providers

                if (usernameClaim == null)
                {
                    throw new InvalidOperationException("Không tìm thấy username trong payload");
                }

                return usernameClaim.Value;
            }
            catch (Exception ex)
            {
                // Xử lý lỗi (có thể log lỗi ở đây)
                throw new InvalidOperationException($"Lỗi khi decode token: {ex.Message}", ex);
            }
        }
    }
}
