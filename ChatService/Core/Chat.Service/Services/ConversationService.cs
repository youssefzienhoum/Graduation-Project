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
       IUserGrpcClient userGrpc,IIssueGrpcClient issueGrpcClient ) : IConversationService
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

            var userId = GetLoggedInUserId();

            var isParticipant = await IsParticipantAsync(
                conversationId,
                userId,
                cancellationToken);

            if (!isParticipant)
                throw new KeyNotFoundException("Conversation not found");

            var conversation = await unitOfWork
                .GetRepository<Conversation, Guid>()
                .GetByIdAsync(
                    new ConversationByIdSpecification(conversationId),
                    cancellationToken);

            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");

            if (conversation.Status == ConversationStatus.Closed)
                return mapper.Map<CloseConversationResponse>(conversation);

            conversation.Status = ConversationStatus.Closed;
            conversation.ClosedAt = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return mapper.Map<CloseConversationResponse>(conversation);

        }


        public async Task<ConversationResponse> CreateConversationAsync(  Guid issueId,CreateConversationRequest request,CancellationToken cancellationToken = default)
        {
            var currentUserId = GetLoggedInUserId();

            var conversationRepository = unitOfWork.GetRepository<Conversation, Guid>();

            // 1. Return the existing conversation if there is one
            var existingConversation = await conversationRepository.GetByIdAsync( new ConversationByIssueIdSpecification(issueId), cancellationToken);

            if (existingConversation is not null)
            {
                if (!await IsParticipantAsync( existingConversation.Id, currentUserId, cancellationToken))
                {
                    throw new UnauthorizedAccessException("You are not allowed to access this conversation.");
                }

                return mapper.Map<ConversationResponse>(existingConversation);
            }

            // 2. Ask IssueService (source of truth) who the two sides are.
            //    request.ExpertId from the client is no longer trusted or used.
            var issueInfo = await issueGrpcClient.GetIssueChatInfoAsync(issueId, cancellationToken);

            if (issueInfo is null)
                throw new KeyNotFoundException("Issue not found.");

            if (issueInfo.AssignedExpertId is not { } expertId || expertId == Guid.Empty)
                throw new InvalidOperationException(
                    "No expert has been assigned to this issue yet.");

            // Only the issue's farmer or its assigned expert may open the chat
            if (currentUserId != issueInfo.FarmerId && currentUserId != expertId)
                throw new UnauthorizedAccessException(
                    "You are not allowed to create a conversation for this issue.");

            // 3. Get both profiles in one gRPC request
            var users = await userGrpc.GetUsersByIdsAsync(
                new[] { issueInfo.FarmerId, expertId },
                cancellationToken);

            if (!users.TryGetValue(issueInfo.FarmerId, out var farmer))
                throw new KeyNotFoundException("Farmer not found.");

            if (!users.TryGetValue(expertId, out var expert))
                throw new KeyNotFoundException("Expert not found.");

            // 4. Create the conversation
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

            conversationRepository.Add(conversation);
            await unitOfWork.SaveChangesAsync(cancellationToken);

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

            var userId = GetLoggedInUserId();

            var isParticipant = await IsParticipantAsync( conversationId, userId,cancellationToken);

            if (!isParticipant)
                throw new KeyNotFoundException("Conversation not found");

            var conversation = await unitOfWork.GetRepository<Conversation, Guid>().GetByIdAsync(
                    new ConversationByIdSpecification(conversationId), cancellationToken);

            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");

            return mapper.Map<ConversationListResponse>(conversation);

        }

        public async Task<ConversationListResponse> GetConversationByIssueIdAsync(Guid issueId, CancellationToken cancellationToken = default)
        {

            var userId = GetLoggedInUserId();

            var conversation = await unitOfWork
                .GetRepository<Conversation, Guid>()
                .GetByIdAsync(
                    new ConversationByIssueIdSpecification(issueId),
                    cancellationToken);

            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");

            var isParticipant = await IsParticipantAsync(
                conversation.Id,
                userId,
                cancellationToken);

            if (!isParticipant)
                throw new KeyNotFoundException("Conversation not found");

            return mapper.Map<ConversationListResponse>(conversation);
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

            return participant is not null ;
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

        public async Task ActiveConversationAsync(Guid issueid, CancellationToken cancellationToken = default)
        {

            var conversation = await unitOfWork.GetRepository<Conversation, Guid>().GetByIdAsync(
                    new ConversationByIssueIdSpecification(issueid), cancellationToken);
            if (conversation is null)
                throw new KeyNotFoundException("Conversation not found");


            conversation.Status = ConversationStatus.Active;
            conversation.StartedAt = DateTime.UtcNow;
            conversation.ClosedAt =null;


            await unitOfWork.SaveChangesAsync(cancellationToken);

        }
    }
}
