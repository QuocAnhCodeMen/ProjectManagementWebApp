using ProjectManage.Domain.Entities;

namespace ProjectManage.Domain.Interfaces
{
    public interface IProjectMemberRepository
    {
        Task<IEnumerable<ProjectMember>?> ProjectMembersAsync(int projectID);
        Task<bool> AddProjectMemberAsync(int projectID, ProjectMember member);
        Task<bool> DeleteProjectMemberAsync(int projectID, int userID);

        Task<List<Project>?> GetAllProjectFromUser(int userId);
        Task<List<User>?> GetAvailableUsersAsync(int projectId);
        Task<int> SaveChangesAsync();


    }
}
