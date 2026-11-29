using AutoMapper;
using Chat.Client.Grpc.ServiceAbstraction;
using Chat.Domain.Contracts;
using Chat.Domain.Entites;
using Chat.Service.Specifications.ConversationSpecifications;
using Chat.ServiceAbstraction;
using Chat.Shared.DTOS.Conversation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Services
{
    public class ConversationService(
        IUnitOfWork unitOfWork, IMapper mapper,
        IHttpContextAccessor httpContextAccesso,
       IUserGrpcClient userGrpc ) : IConversationService
    {
        public async Task ArchiveConversationAsync(Guid conversationId, CancellationToken cancellationToken = default)
        {
            var userId = GetLoggedInUserId();

            var participant = await unitOfWork
                .GetRepository<ConversationParticipant, Guid>()
                .GetByIdAsync(
                    new ConversationParticipantByUserAndConversationSpecification(conversationId, userId),cancellationToken);

            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");

            if (participant.IsArchived)
                return;

            participant.IsArchived = true;
            participant.ArchivedAt = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<CloseConversationResponse> CloseConversationAsync(Guid conversationId, CancellationToken cancellationToken = default)
        {

            var conversation = await unitOfWork
               .GetRepository<Conversation, Guid>()
                  .GetByIdAsync(
               new Specifications.ConversationSpecifications
                  .ConversationByIdSpecification(conversationId));

            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");

            var userId = GetLoggedInUserId();

            if (!await IsParticipantAsync(conversationId, userId,cancellationToken))
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to close this conversation.");
            }

            conversation.Status = ConversationStatus.Closed;
            conversation.ClosedAt = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<CloseConversationResponse>(conversation);


        }


        public async Task<ConversationResponse> CreateConversationAsync(  Guid issueId,CreateConversationRequest request,CancellationToken cancellationToken = default)
        {
            var currentUserId = GetLoggedInUserId();

            if (request.ExpertId == Guid.Empty)
                throw new ArgumentException("Expert Id is required.");

            if (request.ExpertId == currentUserId)
                throw new ArgumentException(
                    "You cannot create a conversation with yourself.");

            var conversationRepository =
                unitOfWork.GetRepository<Conversation, Guid>();

            // 1. Check existing conversation
            var existingConversation =
                await conversationRepository.GetByIdAsync(
                    new ConversationByIssueIdSpecification(issueId),
                    cancellationToken);

            if (existingConversation is not null)
            {
                if (!await IsParticipantAsync(
                    existingConversation.Id,
                    currentUserId,
                    cancellationToken))
                {
                    throw new UnauthorizedAccessException(
                        "You are not allowed to access this conversation.");
                }

                return mapper.Map<ConversationResponse>(existingConversation);
            }

            // 2. Get users in one gRPC request
            var users = await userGrpc.GetUsersByIdsAsync(
                new[] { currentUserId, request.ExpertId },
                cancellationToken);

            if (!users.TryGetValue(currentUserId, out var farmer))
                throw new KeyNotFoundException("Current user not found.");

            if (!users.TryGetValue(request.ExpertId, out var expert))
                throw new KeyNotFoundException("Expert not found.");

            // 3. Create conversation
            var now = DateTime.UtcNow;

            var conversation = new Conversation
            {
                IssueId = issueId,
                Status = ConversationStatus.Active,
                StartedAt = now,

                Participants = new List<ConversationParticipant>
        {
            new()
            {
                UserId = farmer.UserId,
                DisplayName = farmer.Name ?? "Farmer",
                ProfileImageUrl = farmer.ProfileImageUrl,
                Role = ParticipantRole.Farmer,
                JoinedAt = now
            },
            new()
            {
                UserId = expert.UserId,
                DisplayName = expert.Name ?? "Expert",
                ProfileImageUrl = expert.ProfileImageUrl,
                Role = ParticipantRole.Expert,
                JoinedAt = now
            }
        }
            };

            // 4. Save once
             conversationRepository.Add(conversation);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Map response
            return mapper.Map<ConversationResponse>(conversation);
        }

        public async Task<IReadOnlyList<ConversationResponse>> GetArchivedConversationsAsync(CancellationToken cancellationToken = default)
        {
            var userId = GetLoggedInUserId();

            var participants = await unitOfWork
                .GetRepository<ConversationParticipant, Guid>()
                .GetAllAsync(
                    new ArchivedConversationsSpecification(userId),
                    cancellationToken);

            var conversations = participants
                .Select(x => x.Conversation)
                .ToList();

            return mapper.Map<IReadOnlyList<ConversationResponse>>(conversations);
        }

        public async Task<ConversationListResponse> GetConversationByIdAsync(Guid conversationId, CancellationToken cancellationToken = default)
        {
            var conversation = await unitOfWork
       .GetRepository<Conversation, Guid>()
       .GetByIdAsync(
           new Specifications.ConversationSpecifications
               .ConversationByIdSpecification(conversationId));

            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");

            return mapper.Map<ConversationListResponse>(conversation);

        }

        public async Task<ConversationListResponse> GetConversationByIssueIdAsync(Guid issueId, CancellationToken cancellationToken = default)
        {
            var conversation = await unitOfWork.GetRepository<Conversation, Guid>().GetByIdAsync(
         new Specifications.ConversationSpecifications
             .ConversationByIssueIdSpecification(issueId));
            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");
            return  mapper.Map<ConversationListResponse>(conversation);
        }

        public async Task<IEnumerable<ConversationListResponse>> GetConversationsByUserIdAsync(CancellationToken cancellationToken = default)
        {
            var userId = GetLoggedInUserId();
            var conversations = await unitOfWork
                .GetRepository<Conversation, Guid>()
                .GetAllAsync(
                    new ConversationsByUserIdSpecification(userId));
           
            return mapper.Map<IEnumerable<ConversationListResponse>>(conversations);
        }

        public async Task<bool> IsParticipantAsync(Guid conversationId, Guid userId, CancellationToken cancellationToken = default)
        {
            var participant = await unitOfWork.GetRepository<ConversationParticipant, Guid>().GetByIdAsync(
                new ConversationParticipantByUserAndConversationSpecification(conversationId,userId),cancellationToken);

            return participant is not null && participant.LeftAt == null;
        }

        public async Task UnarchiveConversationAsync(Guid conversationId, CancellationToken cancellationToken = default)
        {
            var userId = GetLoggedInUserId();

            var participantRepository =
                unitOfWork.GetRepository<ConversationParticipant, Guid>();

            var participant = await participantRepository.GetByIdAsync(
                new ConversationParticipantByUserAndConversationSpecification(
                    conversationId,
                    userId),
                cancellationToken);

            if (participant is null || participant.LeftAt != null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");

            if (!participant.IsArchived)
                return;

            participant.IsArchived = false;
            participant.ArchivedAt = null;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task LeaveConversationPermanentlyAsync(  Guid conversationId,CancellationToken cancellationToken = default)
        {
            var userId = GetLoggedInUserId();

            var participant = await unitOfWork.GetRepository<ConversationParticipant, Guid>()
                .GetByIdAsync(
                    new ConversationParticipantByUserAndConversationSpecification( conversationId,userId), cancellationToken);

            if (participant is null)
                throw new UnauthorizedAccessException(
                    "You are not a participant in this conversation.");

            // Already left
            if (participant.LeftAt.HasValue)
                return;

            participant.LeftAt = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private Guid GetLoggedInUserId()
        {
            var user = httpContextAccesso.HttpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException(
                    "User not authenticated.");

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId, out var id))
                throw new UnauthorizedAccessException(
                    "Invalid User Id.");

            return id;
        }
    }
}
