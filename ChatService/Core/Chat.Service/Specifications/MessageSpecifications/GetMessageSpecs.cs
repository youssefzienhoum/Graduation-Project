using Chat.Shared.DTOS.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Specifications.MessageSpecifications
{
    internal class GetMessageSpecs : BaseSpecification<Domain.Entites.Message>
    {
        public GetMessageSpecs(MessageQueryParams messageQuery)
            : base(m => m.ConversationId == messageQuery.ConversationId && m.Conversation.Status != Domain.Entites.ConversationStatus.Closed)
        {
            AddInclude(m => m.Attachments);
            AddInclude(m => m.Deletions);
            AddOrderBy(m => m.SentAt);
            ApplyPagination(messageQuery.PageSize,messageQuery.pageIndex);
        }
    }
}
