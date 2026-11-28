using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
  

    public  class TranslationKeysAdminSpecification: BaseSpecification<TranslationKey>
    {
        public TranslationKeysAdminSpecification(string? search = null, string? @namespace = null)
            : base(BuildCriteria(search, @namespace))
        {
            Includes.Add(key => key.Translations);

            AddOrderBy(key => key.Namespace);
        }

        private static Expression<Func<TranslationKey, bool>> BuildCriteria(string? search,string? @namespace)
        {
            return key =>
                (string.IsNullOrWhiteSpace(search) ||
                 key.Key.Contains(search) ||
                 (key.Description != null &&
                  key.Description.Contains(search)) ||
                 key.Namespace.Contains(search))
                &&
                (string.IsNullOrWhiteSpace(@namespace) ||
                 key.Namespace == @namespace);
        }
    }
}
