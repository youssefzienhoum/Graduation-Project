using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class MissingTranslationKeysSpecification : BaseSpecification<TranslationKey>
    {
        public MissingTranslationKeysSpecification(
         Guid languageId,
         string? @namespace = null)
         : base(key =>
             (string.IsNullOrWhiteSpace(@namespace) ||
              key.Namespace == @namespace) &&

             !key.Translations.Any(translation =>
                 translation.LanguageId == languageId &&
                 translation.Value != null &&
                 translation.Value.Trim() != ""))
    {
        AddOrderBy(key => key.Namespace);
    }
}
}
