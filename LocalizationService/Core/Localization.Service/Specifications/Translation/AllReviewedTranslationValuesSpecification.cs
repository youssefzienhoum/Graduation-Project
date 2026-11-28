using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class AllReviewedTranslationValuesSpecification
    : BaseSpecification<TranslationValue>
    {
        public AllReviewedTranslationValuesSpecification()
           : base(value =>
            value.IsReviewed &&
            value.Value != null &&
            value.Value.Trim() != "")
        {
        }
    }
}
