using ProjectManage.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Application.Interfaces
{
    public interface IProjectRoomService
    {
        Task<bool> CreateProjectAndRoomAsync(ProjectCreateDto createDto);
    }
}
