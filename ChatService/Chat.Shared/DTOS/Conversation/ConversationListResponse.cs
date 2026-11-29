using Chat.Domain.Entites;
using Chat.Shared.DTOS.Message;
using Chat.Shared.DTOS.Participant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Shared.DTOS.Conversation
{
    public record ConversationListResponse(
    Guid Id,
    Guid IssueId,
    ConversationStatus Status,
    ParticipantResponse OtherParticipant,
    MessagePreviewResponse? LastMessage,
    int UnreadCount
);
}
