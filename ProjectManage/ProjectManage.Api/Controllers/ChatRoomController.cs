using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProjectManage.Api.Base;
using ProjectManage.Application.DTOs;
using ProjectManage.Application.Interfaces;

namespace ProjectManage.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatRoomController : ControllerBase
    {
        private readonly IChatRoomService _chatRoomService;
        public ChatRoomController(IChatRoomService chatRoomService)
        {
            _chatRoomService = chatRoomService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllRoom() {
            var res = await _chatRoomService.GetAllChatRooms();
            return ResponseEntity<List<ChatRoomlistDto>>.Ok(res);
        
        }
        [HttpGet("{projectId}")]
        public async Task<IActionResult> GetAllRoomInProject(int projectId) {
            var res = await _chatRoomService.GetAllChatRoomsInProject(projectId);
            return res is null
                ? ResponseEntity<string>.Fail("GetAllRoomInProject fail!!!")
                : ResponseEntity<List<ChatRoomlistDto>>.Ok(res, "GetAllRoomInProject Success!!!");


        }
        //[Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateChatRoom([FromBody]ChatRoomCreateDto roomCreateDto){
            var res = await _chatRoomService.CreateChatRoomAsync(roomCreateDto);
            return res
                ? ResponseEntity<string>.Ok("CreateChatRoom Success!!")
                : ResponseEntity<string>.Fail("CreateChatRoom Fail!!");
        }
        [HttpPut("{roomId}")]
        public async Task<IActionResult> UpdateChatRoom(int roomId, [FromBody] ChatRoomUpdateDto roomUpdateDto) {
            var res = await _chatRoomService.UpdateChatRoomAsync(roomId, roomUpdateDto);
            return res
                ? ResponseEntity<string>.Ok("UpdateChatRoom Success!!!")
                : ResponseEntity<string>.Fail("UpdateChatRoom Fail!!!");
        }
        [HttpDelete("{roomId}")]
        public async Task<IActionResult> DeleteChatRoom(int roomId)
        {
            var res = await _chatRoomService.DeleteChatRoomAsync(roomId);
            return res
               ? ResponseEntity<string>.Ok("DeleteChatRoom Success!!!")
               : ResponseEntity<string>.Fail("DeleteChatRoom Fail!!!");
        }


    }
}
