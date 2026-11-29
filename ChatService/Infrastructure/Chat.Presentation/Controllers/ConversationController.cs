using Chat.ServiceAbstraction;
using Chat.Shared.DTOS.Conversation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chat.Presentation.Controllers
{
    [ApiController]
    [Route("api/v1/conversations")]
    [Authorize]
    public class ConversationController(
        IConversationService conversationService) : ControllerBase
    {
        // Create Conversation
        [HttpPost("{issueId:guid}")]
        public async Task<IActionResult> CreateConversation(
            Guid issueId,
            [FromBody] CreateConversationRequest request,
            CancellationToken cancellationToken)
        {
            var response = await conversationService.CreateConversationAsync(
                issueId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetConversationById),
                new { conversationId = response.Id },
                response);
        }

        // Get Conversation By Id
        [HttpGet("{conversationId:guid}")]
        public async Task<IActionResult> GetConversationById(
            Guid conversationId,
            CancellationToken cancellationToken)
        {
            var response = await conversationService.GetConversationByIdAsync(
                conversationId,
                cancellationToken);

            return Ok(response);
        }

        // Get Conversation By Issue Id
        [HttpGet("issue/{issueId:guid}")]
        public async Task<IActionResult> GetConversationByIssueId(
            Guid issueId,
            CancellationToken cancellationToken)
        {
            var response = await conversationService.GetConversationByIssueIdAsync(
                issueId,
                cancellationToken);

            return Ok(response);
        }

        // Get Current User Conversations
        [HttpGet]
        public async Task<IActionResult> GetConversations(
            CancellationToken cancellationToken)
        {
            var response = await conversationService.GetConversationsByUserIdAsync(
                cancellationToken);

            return Ok(response);
        }

        // Close Conversation
        [HttpPatch("{conversationId:guid}/close")]
        public async Task<IActionResult> CloseConversation(
            Guid conversationId,
            CancellationToken cancellationToken)
        {
            var response = await conversationService.CloseConversationAsync(
                conversationId,
                cancellationToken);

            return Ok(response);
        }

        // Archive Conversation
        [HttpPatch("{conversationId:guid}/archive")]
        public async Task<IActionResult> ArchiveConversation(
            Guid conversationId,
            CancellationToken cancellationToken)
        {
            await conversationService.ArchiveConversationAsync(
                conversationId,
                cancellationToken);

            return NoContent();
        }

        // Unarchive Conversation
        [HttpPatch("{conversationId:guid}/unarchive")]
        public async Task<IActionResult> UnarchiveConversation(
            Guid conversationId,
            CancellationToken cancellationToken)
        {
            await conversationService.UnarchiveConversationAsync(
                conversationId,
                cancellationToken);

            return NoContent();
        }

        // Get Archived Conversations
        [HttpGet("archived")]
        public async Task<IActionResult> GetArchivedConversations(
            CancellationToken cancellationToken)
        {
            var response = await conversationService.GetArchivedConversationsAsync(
                cancellationToken);

            return Ok(response);
        }
    }
}