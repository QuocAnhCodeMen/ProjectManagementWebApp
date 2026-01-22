using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ProjectMemberNotifyUnitOfWork : IProjectMemberNotifyUnitOfWork
    {
        public IProjectMemberRepository _projectMemberRepo { get; }

        public INotificationRepository _nofityRepo { get; }
        private readonly ProjectDbContext _projectDb;
        public ProjectMemberNotifyUnitOfWork(IProjectMemberRepository projectMemberRepo, 
            INotificationRepository nofityRepo, 
            ProjectDbContext projectDb)
        {
            _projectMemberRepo = projectMemberRepo;
            _nofityRepo = nofityRepo;
            _projectDb = projectDb;
        }

        public async Task BeginTransactionAsync()
        {
            await _projectDb.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            await _projectDb.Database.CommitTransactionAsync();
        }

        public void Dispose()
        {
            _projectDb.Dispose();
        }

        public async Task RollbackTransactionAsync()
        {
            await _projectDb.Database.RollbackTransactionAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _projectDb.SaveChangesAsync();
        }
    }
}
