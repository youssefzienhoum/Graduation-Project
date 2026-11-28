using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Localization.Service.Specifications.Translation
{
    public class TranslationKeysForBundleSpecification : BaseSpecification<TranslationKey>
    {
        public TranslationKeysForBundleSpecification(string? @namespace, Guid languageId)
        : base(key =>
            (string.IsNullOrWhiteSpace(@namespace)
             || key.Namespace == @namespace)
            &&
            key.Translations.Any(t =>
                t.LanguageId == languageId))
        {
            AddIncludeChain(query =>
                query.Include(key => key.Translations
                    .Where(t => t.LanguageId == languageId)));

            AddOrderBy(key => key.Namespace);
        }
    }
}
