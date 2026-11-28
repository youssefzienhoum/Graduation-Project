using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class TranslationKeyByNameSpecification : BaseSpecification<TranslationKey>
    {
        public TranslationKeyByNameSpecification(string key, string @namespace)
            : base(x =>
                x.Key == key &&
                x.Namespace == @namespace)
        {
        }
    }
}
