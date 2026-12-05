using Chat.Domain.Entites;
using Chat.Shared.DTOS.Conversation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.ServiceAbstraction
{
    public interface IConversationService
    {
       
        Task <ConversationResponse> CreateConversationAsync(Guid issueid ,CreateConversationRequest request, CancellationToken cancellationToken = default);
        Task<ConversationListResponse> GetConversationByIdAsync(Guid conversationId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ConversationListResponse>> GetConversationsByUserIdAsync( CancellationToken cancellationToken = default);
        Task<ConversationListResponse> GetConversationByIssueIdAsync(Guid issueId, CancellationToken cancellationToken = default);
        Task <CloseConversationResponse> CloseConversationAsync(Guid conversationId, CancellationToken cancellationToken = default);
        Task ActiveConversationAsync(Guid issueid, CancellationToken cancellationToken = default);
        Task ArchiveConversationAsync( Guid conversationId, CancellationToken cancellationToken = default);

        Task UnarchiveConversationAsync(  Guid conversationId,  CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ConversationResponse>> GetArchivedConversationsAsync(  CancellationToken cancellationToken = default);
        Task LeaveConversationPermanentlyAsync( Guid conversationId, CancellationToken cancellationToken = default);

        //hub
        Task<bool> IsParticipantAsync( Guid conversationId,Guid userId,CancellationToken cancellationToken = default);

    }
}
