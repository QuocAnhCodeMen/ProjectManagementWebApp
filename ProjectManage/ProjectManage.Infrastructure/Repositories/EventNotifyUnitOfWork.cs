using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class EventNotifyUnitOfWork : IEventNotifyUnitOfWork
    {
        public IEventRepository _eventRepository { get; }

        public INotificationRepository _notificationRepository { get; }
        private readonly ProjectDbContext _projectDb;
        public EventNotifyUnitOfWork(IEventRepository eventRepository, 
            INotificationRepository notificationRepository, 
            ProjectDbContext projectDb)
        {
            _eventRepository = eventRepository;
            _notificationRepository = notificationRepository;
            _projectDb = projectDb;
        }

        public async Task BeginTransactionAsync()
        {
            await _projectDb.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _projectDb.Database.CommitTransactionAsync();
        }

        public void Dispose()
        {
            _projectDb.Dispose();
        }

        public async Task RollBackAsync()
        {
            await _projectDb.Database.RollbackTransactionAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _projectDb.SaveChangesAsync();
        }
    }
}
