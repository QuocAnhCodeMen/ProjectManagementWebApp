using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Mapper
{
    public class UserMapper
    {
        public  LeaderViewModel ToLeaderViewModel(UserListDto userListDto)
        {
            return new LeaderViewModel()
            {
                Id = userListDto.Id,
                Name = userListDto.UserName
            };
        }
        public List<LeaderViewModel> ToListLeaderViewModel(List<UserListDto> userListDtos)
        {
            var listLeaders = from u in userListDtos
                              select ToLeaderViewModel(u);
            return listLeaders.ToList();
        }
    }
}
