using Localization.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class TranslationKeyByIdSpecification : BaseSpecification<TranslationKey>
    {
        public TranslationKeyByIdSpecification(Guid id)
            : base(key => key.Id == id)
        {
            AddIncludeChain(query =>
              query.Include(key => key.Translations)
                   .ThenInclude(translation => translation.Language));
        }
    }
}
