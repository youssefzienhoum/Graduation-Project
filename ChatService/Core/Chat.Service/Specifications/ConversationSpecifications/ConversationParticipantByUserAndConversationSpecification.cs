using Chat.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Specifications.ConversationSpecifications
{
    internal class ConversationParticipantByUserAndConversationSpecification
    : BaseSpecification<ConversationParticipant>
    {
        public ConversationParticipantByUserAndConversationSpecification(
            Guid conversationId,
            Guid userId)
            : base(x =>
                x.ConversationId == conversationId &&
                x.UserId == userId)
        {
        }
    }
}
