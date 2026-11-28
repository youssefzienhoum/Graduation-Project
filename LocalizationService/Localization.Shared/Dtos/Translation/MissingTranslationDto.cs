using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Shared.Dtos.Translation
{
    public  record  MissingTranslationDto(
        Guid Id,
        string Key,
        string Namespace,
        string? Description
        )
    {
    }
}
