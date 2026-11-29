using Chat.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Specifications.ConversationSpecifications
{
    internal class ArchivedConversationsSpecification
     : BaseSpecification<ConversationParticipant>
    {
        public ArchivedConversationsSpecification(Guid userId)
            : base(x => x.UserId == userId && x.IsArchived)
        {
            AddInclude(x => x.Conversation);
            AddOrderByDesc(x => x.ArchivedAt);
        }
    }
}
