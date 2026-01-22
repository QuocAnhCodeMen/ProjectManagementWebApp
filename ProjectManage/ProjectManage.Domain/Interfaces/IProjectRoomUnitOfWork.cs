using ProjectManage.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Domain.Interfaces
{
    public interface IProjectRoomUnitOfWork:IDisposable
    {
        IProjectRepository _projectRepository {  get; }
        IChatRoomRepository _chatRoomRepository { get; }
        Task<int> SaveChangesAsync();
        System.Threading.Tasks.Task BeginTransactionAsync();
        System.Threading.Tasks.Task CommitAsync();
        System.Threading.Tasks.Task RollbackAsync();


    }
}
