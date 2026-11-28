using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class TranslationKeysForCoverageSpecification : BaseSpecification<TranslationKey>
    {
        public TranslationKeysForCoverageSpecification()
            : base(key => true)
        {
        }
    }
}
