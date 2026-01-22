using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Mapper
{
    public class NotificationMapper
    {
        public NotifyViewModel ToViewModel( NotificationListDto dto)
        {
            return new NotifyViewModel
            {
                Type = dto.Type,
                Content = dto.Content
            };
        }
        public  List<NotifyViewModel> ToViewModels(
         IEnumerable<NotificationListDto> dtos)
            {
                return dtos
                    .Select(x => ToViewModel(x))
                    .ToList();
            }

    }
}
