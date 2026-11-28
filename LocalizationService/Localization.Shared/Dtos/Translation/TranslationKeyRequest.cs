using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Shared.Dtos.Translation
{
    public  record  TranslationKeyRequest(
        string Key,
        string? Description,
        string? Namespace
    )
    {
    }
}
