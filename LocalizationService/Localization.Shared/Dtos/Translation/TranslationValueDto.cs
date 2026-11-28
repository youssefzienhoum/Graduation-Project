using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Shared.Dtos.Translation
{
    public  record  TranslationValueDto(
        Guid Id ,
        string Value,
        string LanguageCode,
         bool IsReviewed,
        bool IsMachineTranslated,
        DateTime UpdatedAt
    )
    {
    }
}
