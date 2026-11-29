using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chat.Domain.Entites;

namespace Chat.Service.Specifications.ConversationSpecifications
{
    internal class ConversationsByUserIdSpecification : BaseSpecification<Conversation>
    {
        public ConversationsByUserIdSpecification(Guid userId)
             : base(x =>
        x.Participants.Any(p =>
            p.UserId == userId &&
            p.LeftAt == null &&
            !p.IsArchived) &&
        x.Status != ConversationStatus.Archived)
        {
            AddInclude(c => c.Participants);
            AddOrderByDesc(c => c.StartedAt);
        }
    }
}
