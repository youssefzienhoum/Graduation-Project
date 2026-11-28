using Hangfire;
using Localization.Domain.Contract;
using Localization.Service.Azur;
using Localization.Service.Jobs;
using Localization.Service.Services.Cache;
using Localization.Service.Services.Translation;
using Localization.ServiceAbstraction;
using Localization.ServiceAbstraction.Azur;
using Localization.ServiceAbstraction.Jobs;
using Localization.ServiceAbstraction.Translation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Localization.Service.DependencyInjection
{
    public static class ServicesExtenstion
    {
        public static IServiceCollection AddLocalizationService(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString =
           configuration.GetConnectionString("Hangfire");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    "Hangfire connection string is missing.");

            services.AddHangfire(config =>
            {
                config
                    .SetDataCompatibilityLevel(
                        CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage(connectionString);
            });

            services.AddHangfireServer(options =>
            {
                options.WorkerCount = 2;
            });

            services.Configure<AzureTranslatorOptions>(configuration.GetSection(AzureTranslatorOptions.SectionName));
            services.AddHttpClient<ITranslationProvider, AzureTranslationProvider>((sp, client) =>
            {
                var endpoint = configuration[$"{AzureTranslatorOptions.SectionName}:Endpoint"]
                               ?? new AzureTranslatorOptions().Endpoint;
                client.BaseAddress = new Uri(endpoint.TrimEnd('/') + "/");
                client.Timeout = TimeSpan.FromSeconds(60);
            });
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration =
                    configuration.GetConnectionString("Redis");

                options.InstanceName = "Localization:";
            });

            services.AddSingleton<  ITranslationCache, MemoryTranslationCache>();

            services.AddScoped< ITranslationJobScheduler, HangfireTranslationJobScheduler>();
            services.AddScoped<ILanguageTranslationJob, LanguageTranslationJob>();
            services.AddScoped<ITranslationProvider, AzureTranslationProvider>();
            services.AddScoped<ILanguageService, LanguageService>();
            services.AddScoped<ITranslationService, TranslationService>();
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(TranslationService).Assembly));
            return services;
        }
    }
}
