using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using System.Net.NetworkInformation;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;
        public EventController(IEventService eventService)
        {
            _eventService = eventService;
        }
        [HttpGet("AllEvents")]
        public async Task<IActionResult> GetAllEvents() {
            var events = await _eventService.GetAllEvent();
            return events is null
                ? ResponseEntity<string>.Fail("GetAllEvents fail!!!")
                : ResponseEntity<List<EventListDto>>.Ok(events);
        }
        [HttpGet("{eventId}/Paricipants")]
        public async Task<IActionResult> GetAllParticipant(int eventId)
        {
            var participants = await _eventService.GetAllParticipants(eventId);
            return participants is null
                 ? ResponseEntity<string>.Fail("GetAllParticipant fail!!!")
                 : ResponseEntity<List<UserListDto>>.Ok(participants);
        }
        [HttpGet("{eventId}")]
        public async Task<IActionResult> GetEventDetail(int eventId)
        {
            var eventDetail = await _eventService.GetEventDetail(eventId);
            return eventDetail is null
                ? ResponseEntity<string>.Fail("GetEventDetail Fail!!!")
                : ResponseEntity<EventDetailDto>.Ok(eventDetail);
        }
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventCreateDto createDto)
        {
            var res = await _eventService.CreateEventAsync(createDto);
            return res
                ? ResponseEntity<string>.Ok("CreateEvent Success!!!")
                : ResponseEntity<string>.Fail("CreateEvent Faild!!!");
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{eventId}")]
        public async Task<IActionResult> UpdateEvent(int eventId, [FromBody] EventUpdateDto updateDto)
        {
            var res = await _eventService.UpdateEventAsync(eventId, updateDto);
            return res
                ? ResponseEntity<string>.Ok("UpdateEvent Success!!!")
                : ResponseEntity<string>.Fail("UpdateEvent Faild!!!");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{eventId}")]
        public async Task<IActionResult> DeleteEvent(int eventId)
        {
            var res = await _eventService.DeleteEventAsync(eventId);
            return res
                ? ResponseEntity<string>.Ok("DeleteEvent Success!!!")
                : ResponseEntity<string>.Fail("DeleteEvent Faild!!!");
        }

        [HttpPost("{eventId}/{userId}")]
        public async Task<IActionResult> AddParticipant(int eventId,int userId)
        {
            var res = await _eventService.AddParticationAsync(eventId, userId);
            return res
                ? ResponseEntity<string>.Ok("AddParticipant Success!!!")
                : ResponseEntity<string>.Fail("AddParticipant Faild!!!");
        }
        [HttpDelete("{eventId}/{userId}")]
        public async Task<IActionResult> RemoveParticipant(int eventId, int userId)
        {
            var res = await _eventService.RemoveParticipantAsync(eventId, userId);
            return res
                ? ResponseEntity<string>.Ok("RemoveParticipant Success!!!")
                : ResponseEntity<string>.Fail("RemoveParticipant Faild!!!");
        }

        [HttpPost("NotifyAllUser")]
        public async Task<IActionResult> CreateEventAndNotifyAllUser([FromBody] EventCreateDto createDto,string type, string content)
        {
            var res = await _eventService.CreateEventAndNotifyAllUsersAsync(createDto, type, content);
            return res
                ? ResponseEntity<string>.Ok("CreateEventAndNotifyAllUser Success!!!")
                : ResponseEntity<string>.Fail("CreateEventAndNotifyAllUser Faild!!!");
        }

    }
}
