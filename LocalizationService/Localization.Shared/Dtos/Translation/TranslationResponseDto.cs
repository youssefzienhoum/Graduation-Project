using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Shared.Dtos.Translation
{
    public class TranslationResponseDto
    {
        public string Language { get; set; } = null!;

        public string Direction { get; set; } = null!;
        public string Namespace { get; set; } = null!;

        public Dictionary<string, string> Translations { get; set; }
            = new();
    }
}
