using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using ProjectManage.Domain.Entities;
using ProjectManage.Domain.Interfaces;
using ProjectManage.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectManage.Infrastructure.Repositories
{
    public class ProjectRoomUnitOfWork : IProjectRoomUnitOfWork
    {
        public IProjectRepository _projectRepository { get; }

        public IChatRoomRepository _chatRoomRepository { get; }
        public ProjectDbContext _projectDb;
        public ILogger<ProjectRoomUnitOfWork> _logger;
        public ProjectRoomUnitOfWork(IProjectRepository projectRepository, 
            IChatRoomRepository chatRoomRepository, 
            ProjectDbContext projectDb, 
            ILogger<ProjectRoomUnitOfWork> logger)
        {
            _projectRepository = projectRepository;
            _chatRoomRepository = chatRoomRepository;
            _projectDb = projectDb;
            _logger = logger;
        }

        public async System.Threading.Tasks.Task BeginTransactionAsync()
        {
             await _projectDb.Database.BeginTransactionAsync();
        }

        public async System.Threading.Tasks.Task CommitAsync()
        {
            await _projectDb.Database.CommitTransactionAsync();
        }

        public async System.Threading.Tasks.Task RollbackAsync()
        {
            await _projectDb.Database.RollbackTransactionAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _projectDb.SaveChangesAsync();
        }

        public void Dispose()
        {
            _projectDb.Dispose();
        }
    }
}

