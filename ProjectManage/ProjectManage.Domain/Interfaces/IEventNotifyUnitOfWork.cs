using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
namespace ProjectManage.Domain.Interfaces
{
    public interface IEventNotifyUnitOfWork : IDisposable
    {
        IEventRepository _eventRepository { get; }
        INotificationRepository _notificationRepository { get; }

        Task  BeginTransactionAsync();
        Task RollBackAsync();
        Task CommitAsync();
        Task<int> SaveChangesAsync();

    }
}
