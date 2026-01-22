using WebServer.MainApp.DTOs;

namespace WebServer.MainApp.Mapper
{
    public class EventMapper
    {
        public List<SchedulerEventViewModel> MapToSchedulerEvents(IEnumerable<EventListDto> events)
        {
            return events
                .Where(e => e.StartTime.HasValue && e.EndTime.HasValue)
                .Select(e => new SchedulerEventViewModel
                {
                    Id = e.Id.ToString(),
                    Title = e.Title ?? "(No title)",
                    Start = e.StartTime!.Value,
                    End = e.EndTime!.Value,
                    Description = e.Description,
                    AllDay = false
                })
                .ToList();
        }
        public  EventCreateDto ToCreateDto(
            SchedulerEventViewModel schedulerEvent,
            int createdBy,
            int? projectId = null)
        {
            if (schedulerEvent == null)
                throw new ArgumentNullException(nameof(schedulerEvent));

            return new EventCreateDto
            {
                Title = schedulerEvent.Title,
                Description = schedulerEvent.Description,

                StartTime = schedulerEvent.AllDay
                    ? schedulerEvent.Start.Date
                    : schedulerEvent.Start,

                EndTime = schedulerEvent.AllDay
                    ? schedulerEvent.End.Date.AddDays(1).AddTicks(-1)
                    : schedulerEvent.End,

                CreatedBy = createdBy,
                RelatedProjectId = projectId
            };
        }

        public  EventUpdateDto ToUpdateDto(
        SchedulerEventViewModel vm,
        int? updatedBy = null,
        int? projectId = null)
        {
            return new EventUpdateDto
            {
                Title = vm.Title,
                Description = vm.Description,
                StartTime = vm.Start,
                EndTime = vm.End,
                CreatedBy = updatedBy,
                RelatedProjectId = projectId
            };
        }
    }
    

}
