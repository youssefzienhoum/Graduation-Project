using Chat.Service.Specifications.MessageSpecifications;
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

        public GetMessageSpecs(MessageQueryParams messageQuery, Guid userId)
                    : base(m => m.ConversationId == messageQuery.ConversationId
                             && !m.Deletions.Any(d => d.UserId == userId))
        {
            AddInclude(m => m.Attachments);

            if (messageQuery.SortingOptions == SortingOptions.DataDescending)
                AddOrderByDesc(m => m.SentAt);
            else
                AddOrderBy(m => m.SentAt);

            ApplyPagination(messageQuery.PageSize, messageQuery.pageIndex);
        }
    }
}