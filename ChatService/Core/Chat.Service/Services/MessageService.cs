using AutoMapper;
using Chat.Client.Grpc.ServiceAbstraction;
using Chat.Domain.Contracts;
using Chat.Domain.Entites;
using Chat.Service.Specifications.ConversationSpecifications;
using Chat.Service.Specifications.MessageSpecifications;
using Chat.ServiceAbstraction;
using Chat.Shared.DTOS.Message;
using Chat.Shared.DTOS.Query;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Services
{
    public class MessageService(
        IUnitOfWork unitOfWork
        ,IMapper mapper
        , IHttpContextAccessor httpContextAccessor) : IMessageService

    {
        public async Task DeleteForEveryoneAsync(Guid messageId, Guid userId, CancellationToken cancellationToken = default)
        {
            var messageRepo = unitOfWork.GetRepository<Message, Guid>();

            var partRepo = unitOfWork.GetRepository<ConversationParticipant, Guid>();

            var message = await messageRepo.GetByIdAsync(new GetMessageByIdSpecs(messageId), cancellationToken);
            if (message is null)
                throw new KeyNotFoundException("Can't Delete Null messages ");

            if (message.IsDeletedForEveryone)
                throw new InvalidOperationException(
                    "Message has already been deleted.");

            var participant = await partRepo.GetByIdAsync(new ConversationParticipantByUserAndConversationSpecification
                (message.ConversationId, userId), cancellationToken);
            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException("You are not a participant in this conversation.");

            if (message.SenderId != userId)
                throw new UnauthorizedAccessException("You are not the sender of this message.");
            
            message.IsDeletedForEveryone = true;
            message.DeletedAt = DateTime.UtcNow;
            message.DeletedBy = userId;

            await unitOfWork.SaveChangesAsync(cancellationToken);

        }

        public async Task DeleteForMeAsync(Guid messageId, Guid userId, CancellationToken cancellationToken = default)
        {
            var messageRepo = unitOfWork.GetRepository<Message, Guid>();

            var partRepo = unitOfWork.GetRepository<ConversationParticipant, Guid>();

            var message = await messageRepo.GetByIdAsync(new GetMessageByIdSpecs(messageId), cancellationToken);
            if (message is null)
                throw new KeyNotFoundException("Can't Delete Null messages ");

            var participant = await partRepo.GetByIdAsync( new ConversationParticipantByUserAndConversationSpecification
                (message.ConversationId, userId), cancellationToken);
            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException("You are not a participant in this conversation.");

            if (message.Deletions.Any(d => d.UserId == userId))
                return;
            message.Deletions.Add(new MessageDeletion
            {
                Id = Guid.NewGuid(),
                MessageId = messageId,
                UserId = userId,
                DeletedAt = DateTime.UtcNow
            });

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<MessageResponse> GetMessageByIdAsync(Guid messageId, CancellationToken cancellationToken = default)
        {
            var userId = GetLoggedInUserId();
            var repo =  unitOfWork.GetRepository<Message,Guid>();

            var PartRepo = unitOfWork.GetRepository<ConversationParticipant,Guid>();

            var message  = await repo.GetByIdAsync(new GetMessageByIdSpecs(messageId));
            if(message is null)
                throw new KeyNotFoundException("Message not found.");

            var participant = await PartRepo.GetByIdAsync(
                new ConversationParticipantByUserAndConversationSpecification(message.ConversationId, userId),cancellationToken);
            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");
            return mapper.Map<MessageResponse>(message);
        }

        public async Task<PaginatedResult<MessageResponse>> GetMessagesAsync(MessageQueryParams messageQuery, CancellationToken cancellationToken = default)
        {
           var userId = GetLoggedInUserId();
            var repo = unitOfWork.GetRepository<Message, Guid>();
            var PartRepo = unitOfWork.GetRepository<ConversationParticipant, Guid>();
            var Messages = await repo.GetAllAsync(new GetMessageSpecs(messageQuery));
            var participant = await PartRepo.GetByIdAsync(
               new ConversationParticipantByUserAndConversationSpecification(messageQuery.ConversationId, userId), cancellationToken);

            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");

            var result = mapper.Map<IReadOnlyList<MessageResponse>>(Messages);
            
            var totalCount = await repo.CountAsync(
                new GetMessageSpecs(messageQuery),
                cancellationToken);
            var pageCount = (int)Math.Ceiling((double)totalCount / messageQuery.PageSize);
            return new(messageQuery.pageIndex , pageCount , totalCount,result);
        }

        public async Task MarkAsDeliveredAsync(Guid conversationId, Guid messageId, Guid userId, CancellationToken cancellationToken = default)
        {
            var MessageRepo =  unitOfWork.GetRepository<Message, Guid>();

            var partRepo = unitOfWork.GetRepository<ConversationParticipant, Guid>();
            var Message = await MessageRepo.GetByIdAsync(new GetMessageByIdSpecs(messageId), cancellationToken);
            
            if (Message is null ||
                    Message.ConversationId != conversationId)
                throw new KeyNotFoundException("Can't Make Null Messages As Deliverd");

            var participant = await partRepo
                .GetByIdAsync(
                new ConversationParticipantByUserAndConversationSpecification(
                conversationId, userId),
                cancellationToken);

            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException();

            if (Message.SenderId == userId)
                throw new InvalidOperationException(
                   "The sender cannot mark their own message as delivered.");
            
            if (Message.IsDeletedForEveryone)
                return;

            

            if (Message.DeliveredAt is null)
            {
                Message.DeliveredAt = DateTime.UtcNow;

                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task MarkAsReadAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken = default)
        {
            var repoMessage = unitOfWork.GetRepository<Message, Guid>();

            var repoPart = unitOfWork.GetRepository<ConversationParticipant, Guid>();

            var messages = await repoMessage.GetAllAsync(new UnreadMessageSpecs(userId,conversationId), cancellationToken);
            
            var participant = await repoPart.GetByIdAsync(
                new ConversationParticipantByUserAndConversationSpecification(conversationId, userId),
                cancellationToken);
            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");
            var readAt = DateTime.UtcNow;

            foreach (var message in messages)
            {
                if (message.ReadAt is null)
                {
                    message.ReadAt = readAt;
                }
            }
            participant.LastReadAt = readAt;
            await unitOfWork.SaveChangesAsync(cancellationToken);

        }

        
        public async Task<MessageResponse> SendMessageAsync(SendMessageRequest request, CancellationToken cancellationToken = default)
        {
            var senderId = GetLoggedInUserId();

            var conversation = await unitOfWork
                .GetRepository<Conversation, Guid>()
                .GetByIdAsync(
                    new ConversationByIdSpecification(request.ConversationId),
                    cancellationToken);

            if (request.ConversationId == Guid.Empty)
                throw new ArgumentException("Invalid conversation ID.");

            if (string.IsNullOrWhiteSpace(request.Content))
                throw new ArgumentException("Message content cannot be empty.");
            
            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found.");

            // 2. Validate participant
            var participant = await unitOfWork
                .GetRepository<ConversationParticipant, Guid>()
                .GetByIdAsync(
                    new ConversationParticipantByUserAndConversationSpecification(
                        request.ConversationId,
                        senderId),
                    cancellationToken);

            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");

            // 3. Create message
            var message = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = request.ConversationId,
                SenderId = senderId,
                Content = request.Content.Trim(),
                SentAt = DateTime.UtcNow
            };

            // 4. Save message
            var Message = unitOfWork
                .GetRepository<Message, Guid>();
            Message.Add(message);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            // 5. Return response
            return mapper.Map<MessageResponse>(message);
        }
        private Guid GetLoggedInUserId()
        {
            var user = httpContextAccessor.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException(
                    "User not authenticated.");

            var userId = user.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId, out var id))
                throw new UnauthorizedAccessException(
                    "Invalid User Id.");

            return id;
        }
    }
}
