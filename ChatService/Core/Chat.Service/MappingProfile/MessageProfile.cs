using AutoMapper;
using Chat.Shared.DTOS.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.MappingProfile
{
    internal class MessageProfile : Profile
    {
        internal MessageProfile()
        {
            CreateMap<Domain.Entites.Message, MessageResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ConversationId, opt => opt.MapFrom(src => src.ConversationId))
                .ForMember(dest => dest.SenderId, opt => opt.MapFrom(src => src.SenderId))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.SentAt, opt => opt.MapFrom(src => src.SentAt))
                .ForMember(dest => dest.Attachments, opt => opt.MapFrom(src => src.Attachments.Select(a => a.FileUrl).ToList()))
                .ForMember(dest => dest.ReadAt, opt => opt.MapFrom(src => src.ReadAt))
                .ForMember(dest => dest.DeliveredAt, opt => opt.MapFrom(src => src.DeliveredAt));
        }
    }
}
