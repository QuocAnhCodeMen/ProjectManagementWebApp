using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
namespace ProjectManage.Domain.Interfaces
{
    public interface IProjectMemberNotifyUnitOfWork : IDisposable
    {
        IProjectMemberRepository _projectMemberRepo { get; }
        INotificationRepository _nofityRepo { get; }
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<int> SaveChangesAsync();

    }
}
