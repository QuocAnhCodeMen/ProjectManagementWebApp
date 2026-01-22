using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;
using ProjectManage.Application.Services;

namespace ProjectManage.Api.Controllers
{
    

    [Route("api/[controller]")]
    [ApiController]
    public class ChatMessageController : ControllerBase
    {
        private readonly IChatMessageService _chatMessageService;
        public ChatMessageController(IChatMessageService chatMessageService)
        {
            _chatMessageService = chatMessageService;
        }

        [HttpGet("{roomId}")]
        public async Task<IActionResult> GetAllChatMessage(int roomId)
        {
            var res = await _chatMessageService.GetAllMessageInProjectAsync(roomId);
            return res is null
                ? ResponseEntity<string>.Fail("Fail")
                : ResponseEntity<List<ChatMessageDto>>.Ok(res);
        }
    }
}
