using Chat.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Specifications.MessageSpecifications;

internal class GetMessageByIdSpecs : BaseSpecification<Message>
{
    public GetMessageByIdSpecs(Guid messageId)
        : base(m => (m.Id == messageId) && (m.Conversation.Status != ConversationStatus.Closed) )
    {
        AddInclude(m => m.Attachments);
        AddInclude(m => m.Deletions);
        AddOrderBy(m => m.SentAt);
    }
}