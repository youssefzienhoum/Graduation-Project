using AutoMapper;
using Chat.Domain.Entites;
using Chat.Shared.DTOS.Conversation;
using Chat.Shared.DTOS.Participant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.MappingProfile
{
    public  class ConversationProfile:Profile
    {
        public ConversationProfile() 
        {
               CreateMap<Conversation, ConversationResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Participants, opt => opt.MapFrom(src => src.Participants.Select(p => p.UserId).ToList()))
                .ForMember(dest => dest.StartedAt, opt => opt.MapFrom(src => src.StartedAt))
                .ForMember(dest => dest.ClosedAt, opt => opt.MapFrom(src => src.ClosedAt))
                .ForMember(dest => dest.IssueId, opt => opt.MapFrom(src => src.IssueId))
                .ForMember(dest => dest.Status , opt => opt.MapFrom(src=> src.Status));

            CreateMap<ConversationParticipant, ParticipantResponse>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.DisplayName))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.ProfileImageUrl , opt => opt.MapFrom(src => src.ProfileImageUrl));
            CreateMap<Conversation, CloseConversationResponse>()
                .ForMember(dest => dest.ConversationId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ClosedAt, opt => opt.MapFrom(src => src.ClosedAt))
                .ForMember(dest => dest.Status , opt => opt.MapFrom(src=> src.Status));

            CreateMap<Conversation, ConversationListResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.OtherParticipant, opt => opt.MapFrom(src => src.Participants))
                .ForMember(dest => dest.Status , opt => opt.MapFrom(src=> src.Status))
                .ForMember(dest => dest.IssueId , opt =>opt.MapFrom(src => src.IssueId))
                .ForMember(dest => dest.UnreadCount , opt => opt.MapFrom(src => src.Messages.Where(m => m.ReadAt == null).Count()));
        }
    }
}
