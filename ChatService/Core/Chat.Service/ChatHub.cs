using Chat.Service.Services;
using Chat.ServiceAbstraction;
using Chat.Shared.DTOS.Message;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service
{
    [Authorize]
    public class ChatHub(IConversationService conversationService,
        IMessageService messageService, IUserConnectionManager userConnection) : Hub
    {

        public async Task JoinConversation(Guid conversationId)
        {
            await EnsureParticipantAsync(conversationId);

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                GetConversationGroup(conversationId), Context.ConnectionAborted);

            await Clients.Group(GetConversationGroup(conversationId))
                .SendAsync("UserJoined", new
                {
                    UserId = GetLoggedInUserId(),
                    ConversationId = conversationId
                });
        }

        public async Task LeaveConversation(Guid conversationId)
        {
            await EnsureParticipantAsync(conversationId);

            var groupName = GetConversationGroup(conversationId);

            await Clients.OthersInGroup(groupName)
                .SendAsync("UserLeft", new
                {
                    UserId = GetLoggedInUserId(),
                    ConversationId = conversationId
                });

            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                groupName,
                Context.ConnectionAborted);
        }


        public async Task SendMessage( SendMessageRequest request)
        {
            await EnsureParticipantAsync(request.ConversationId);

            if (string.IsNullOrWhiteSpace(request.Content))
                throw new HubException("Message content cannot be empty.");

            var senderId = GetLoggedInUserId();

            var message = await messageService.SendMessageAsync(
                request,
                Context.ConnectionAborted);

            await Clients.Group(GetConversationGroup(request.ConversationId))
                .SendAsync("ReceiveMessage", message);
        }

        public async Task Typing(Guid conversationId)
        {
            await EnsureParticipantAsync(conversationId);

            await Clients.OthersInGroup(GetConversationGroup(conversationId))
                .SendAsync("UserTyping", new
                {
                    ConversationId = conversationId,
                    UserId = GetLoggedInUserId()
                });
        }


        public async Task StopTyping(Guid conversationId)
        {
            await EnsureParticipantAsync(conversationId);

            await Clients.OthersInGroup(GetConversationGroup(conversationId))
                .SendAsync("UserStoppedTyping", new
                {
                    ConversationId = conversationId,
                    UserId = GetLoggedInUserId()
                });
        }


        public async Task MarkMessageDelivered(
    Guid conversationId,
    Guid messageId)
        {
            await EnsureParticipantAsync(conversationId);

            var userId = GetLoggedInUserId();

            await messageService.MarkAsDeliveredAsync(
                conversationId,
                messageId,
                userId,
                Context.ConnectionAborted);

            await Clients.Group(GetConversationGroup(conversationId))
                .SendAsync("MessageDelivered", new
                {
                    ConversationId = conversationId,
                    MessageId = messageId,
                    DeliveredBy = userId
                });
        }

        public async Task MarkMessagesRead(Guid conversationId)
        {
            await EnsureParticipantAsync(conversationId);

            var userId = GetLoggedInUserId();

            await messageService.MarkAsReadAsync(
                conversationId,
                userId,
                Context.ConnectionAborted);

            await Clients.Group(GetConversationGroup(conversationId))
                .SendAsync("MessagesRead", new
                {
                    ConversationId = conversationId,
                    ReadBy = userId,
                    ReadAt = DateTime.UtcNow
                });
        }


        public override async Task OnConnectedAsync()
        {
            var userId = GetLoggedInUserId();

            var isFirstConnection =
                userConnection.AddConnection(
                    userId,
                    Context.ConnectionId);

            if (isFirstConnection)
            {
                await Clients.Others.SendAsync("UserOnline", userId);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (Guid.TryParse(Context.UserIdentifier, out var userId))
            {
                var isOffline =
                    userConnection.RemoveConnection(
                        userId,
                        Context.ConnectionId);

                if (isOffline)
                {
                    await Clients.Others.SendAsync("UserOffline", userId);
                }
            }

            await base.OnDisconnectedAsync(exception);
        }


        private static string GetConversationGroup(Guid conversationId)
     => $"conversation:{conversationId}";


        // Delete for everyone
   
        private async Task EnsureParticipantAsync(Guid conversationId)
        {
            var userId = GetLoggedInUserId();

            var isParticipant =
                await conversationService.IsParticipantAsync(
                    conversationId,
                    userId,
                    Context.ConnectionAborted);

            if (!isParticipant)
                throw new HubException(
                    "You are not a participant in this conversation.");
        }
        private Guid GetLoggedInUserId()
        {
            var userId = Context.User?
                .FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userId, out var id))
                throw new HubException("Invalid or missing User Id.");

            return id;
        }
    }
}
