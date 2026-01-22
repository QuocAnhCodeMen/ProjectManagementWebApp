using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IJwtAuthService
    {
        string? GenerateToken(User userLogin);
        string DecodePayloadToken(string token);
    }
}
