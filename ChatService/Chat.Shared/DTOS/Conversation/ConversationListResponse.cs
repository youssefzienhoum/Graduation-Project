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
    bool IsArchived,
    DateTime StartedAt,
    DateTime? LastMessageAt,
    ParticipantResponse OtherParticipant,
    MessagePreviewResponse? LastMessage,
    int UnreadCount
);
}
