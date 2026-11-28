using AutoMapper;
using Localization.Domain.Entities;
using Localization.Shared.Dtos.Translation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.MapperProfile
{
    public  class TranslationProfile:Profile
    {
        public TranslationProfile()
        {
            CreateMap<Language, TranslationResponseDto>()
                .ForMember(
                    dest => dest.Language,
                    opt => opt.MapFrom(src => src.Code))
                .ForMember(
                    dest => dest.Direction,
                    opt => opt.MapFrom(src =>
                        src.Direction == TextDirection.RightToLeft
                            ? "rtl"
                            : "ltr"))
                .ForMember(
                    dest => dest.Translations,
                    opt => opt.Ignore())
              .ForMember(
                dest => dest.Namespace,
                opt => opt.Ignore());

            CreateMap<TranslationKeyRequest, TranslationKey>()
             .ForMember(dest => dest.Id, opt => opt.Ignore())
             .ForMember(dest => dest.Translations, opt => opt.Ignore());

            CreateMap<TranslationKey, TranslationKeyAdminDto>()
                .ForMember(
                    dest => dest.TranslationCount,
                    opt => opt.MapFrom(src => src.Translations.Count));


            CreateMap<TranslationKey, TranslationKeyDetailsDto>();

            CreateMap<TranslationValue, TranslationValueDto>()
                .ForMember(
                    dest => dest.LanguageCode,
                    opt => opt.MapFrom(src => src.Language.Code));


            CreateMap<TranslationValue, TranslationValueDto>()
    .ForMember(dest => dest.LanguageCode,
        opt => opt.MapFrom(src => src.Language.Code))
    .ForMember(dest => dest.Value,
        opt => opt.MapFrom(src => src.Value))
    .ForMember(dest => dest.IsReviewed,
        opt => opt.MapFrom(src => src.IsReviewed))
    .ForMember(dest => dest.IsMachineTranslated,
        opt => opt.MapFrom(src => src.IsMachineTranslated))
    .ForMember(dest => dest.UpdatedAt,
        opt => opt.MapFrom(src => src.UpdatedAt));

            CreateMap<Language, TranslationCoverageDto>()
      .ForMember(dest => dest.LanguageCode,
          opt => opt.MapFrom(src => src.Code))
      .ForMember(dest => dest.LanguageName,
          opt => opt.MapFrom(src => src.Name))
      .ForMember(dest => dest.TotalKeys,
          opt => opt.Ignore())
      .ForMember(dest => dest.TranslatedKeys,
          opt => opt.Ignore())
      .ForMember(dest => dest.MissingKeys,
          opt => opt.Ignore())
      .ForMember(dest => dest.ReviewedTranslations,
          opt => opt.Ignore())
      .ForMember(dest => dest.CoveragePercentage,
          opt => opt.Ignore())
      .ForMember(dest => dest.ReviewedTranslations,
          opt => opt.Ignore());

            CreateMap<TranslationKey, MissingTranslationDto>();


        }

    }
}
