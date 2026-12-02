using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Specifications.MessageSpecifications
{
    internal class UnreadMessageSpecs : BaseSpecification<Domain.Entites.Message>
    {
        public UnreadMessageSpecs(Guid userId, Guid conversationId)
            : base(m => m.ConversationId == conversationId 
            && m.SenderId != userId 
            && m.ReadAt == null 
            && m.IsDeletedForEveryone == false
            && !m.Deletions.Any(d => d.UserId == userId)
            && m.Conversation.Status != Domain.Entites.ConversationStatus.Closed)
        {
            AddInclude(m => m.Attachments);
            AddInclude(m => m.Deletions);
            AddOrderBy(m => m.SentAt);
        }
    }
}
