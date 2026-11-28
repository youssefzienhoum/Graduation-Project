using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Shared.Dtos.Translation
{
    public record TranslationCoverageDto(
        string LanguageCode,
        string LanguageName,
        int TotalKeys,
        int TranslatedKeys,
        int MissingKeys,
        int ReviewedTranslations,
        decimal CoveragePercentage,
        decimal reviewPercentage

        )
    {
    }
}
