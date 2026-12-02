using Chat.ServiceAbstraction;
using Chat.Shared.DTOS.Query;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/messages")]
    [Authorize]
    public class messageController(IMessageService messageService) : ControllerBase
    {
        // Get Messages By Conversation Id
        [HttpGet("{message:guid}")]
        public async Task<IActionResult> GetMessagesById(
            Guid conversationId,
            CancellationToken cancellationToken)
        {
            var response = await messageService.GetMessageByIdAsync(
                conversationId,
                cancellationToken);
            return Ok(response);
        }
        [HttpGet("messages/")]
        public async Task<IActionResult> GetMessages(
            [FromQuery] MessageQueryParams messageQuery,
            CancellationToken cancellationToken)
        {
            var response = await messageService.GetMessagesAsync(
                messageQuery,
                cancellationToken);
            return Ok(response);
        }

    }
}
