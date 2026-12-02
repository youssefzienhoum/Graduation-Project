using Chat.Service.Services;
using Chat.ServiceAbstraction;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Dependencyinjection
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddService(this IServiceCollection services, IConfiguration configuration)

        {
            services.AddScoped<IConversationService, ConversationService>();
            services.AddSignalR();
            services.AddSingleton<IUserConnectionManager, UserConnectionManager>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile.ConversationProfile).Assembly));
            services.AddHttpContextAccessor();

            return services;
        }
    }
}
