using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class AllNonEmptyTranslationValuesSpecification : BaseSpecification<TranslationValue>
    {
        public AllNonEmptyTranslationValuesSpecification()
            : base(value =>
            value.Value != null &&
            value.Value.Trim() != "")
        {
        }
    }
}
