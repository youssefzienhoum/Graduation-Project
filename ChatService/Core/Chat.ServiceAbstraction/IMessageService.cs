using Chat.Shared.DTOS.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.ServiceAbstraction
{
    public  interface  IMessageService
    {
        Task<MessageResponse> SendMessageAsync(SendMessageRequest request, CancellationToken cancellationToken = default);
        Task<MessageResponse> GetMessageByIdAsync(Guid messageId,CancellationToken cancellationToken = default);


        Task<IReadOnlyList<MessageResponse>> GetMessagesAsync( Guid conversationId,int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);


        Task MarkAsDeliveredAsync( Guid conversationId,  Guid messageId, Guid userId,  CancellationToken cancellationToken = default);

        Task MarkAsReadAsync(  Guid conversationId, Guid userId,  CancellationToken cancellationToken = default);

        Task<MarkMessagesReadResponse> MarkAsReadAsync(Guid conversationId,CancellationToken cancellationToken = default);

        Task DeleteForMeAsync(Guid messageId, Guid userId, CancellationToken cancellationToken = default);

        Task DeleteForEveryoneAsync(  Guid messageId, Guid userId, CancellationToken cancellationToken = default);
    }
}
   