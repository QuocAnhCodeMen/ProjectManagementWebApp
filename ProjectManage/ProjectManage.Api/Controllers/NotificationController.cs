using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private INotificationService _nofiticationService;
        public NotificationController(INotificationService nofiticationService)
        {
            _nofiticationService = nofiticationService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateNotify([FromBody] NotificationCreateDto createDto)
        {
            var res = await _nofiticationService.CreateNotifyAsync(createDto);
            return res
                ? ResponseEntity<string>.Ok("CreateNotify Success!!!")
                : ResponseEntity<string>.Fail("CreateNotify Fail!!");

        }
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetNotifyFromUser(int userId)
        {
            var res = await _nofiticationService.GetAllNotificationsFromUser(userId);
            return res is not null
                ? ResponseEntity<List<NotificationListDto>>.Ok(res, "GetNotifyFromUser Success!!!")
                : ResponseEntity<string>.Fail("GetNotifyFromUser Fail!!");

        }
        [HttpGet("{userId}/unread-count")]
        public async Task<IActionResult> GetUnReadCount(int userId)
        {
            var res = await _nofiticationService.GetUnreadCountFromUserAsync(userId);
            return ResponseEntity<int>.Ok(res);
        }

        [HttpPut("{userId}/all-is-read")]
        public async Task<IActionResult> UpdatedNotifyAllIsRead(int userId)
        {
            var res = await _nofiticationService.AllNotifyIsRead(userId);
            return res
                ? ResponseEntity<string>.Ok("UpdatedNotifyAllIsRead Success!!!")
                : ResponseEntity<string>.Fail("UpdatedNotifyAllIsRead Fail!!");
        }
        [HttpPut("{notifyId}")]
        public async Task<IActionResult> UpdateNotifyIsRead(int notifyId)
        {
            var res = await _nofiticationService.UpddateSetReadAsync(notifyId);
            return res
                ? ResponseEntity<string>.Ok("UpdateNotifyIsRead Success!!!")
                : ResponseEntity<string>.Fail("UpdateNotifyIsRead Fail!!");
        }

        [HttpPost("NotifyAll")]
        public async Task<IActionResult> NotifyAllUsers(string type, string content)
        {
            var res = await _nofiticationService.NotifyAllUserAsync(type, content);
            return res
               ? ResponseEntity<string>.Ok("NotifyAllUsers Success!!!")
               : ResponseEntity<string>.Fail("NotifyAllUsers Fail!!");
        }
    }
}