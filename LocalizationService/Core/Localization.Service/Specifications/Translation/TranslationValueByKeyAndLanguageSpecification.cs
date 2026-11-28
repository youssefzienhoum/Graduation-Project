using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.Translation
{
    public  class TranslationValueByKeyAndLanguageSpecification: BaseSpecification<TranslationValue>
    {
        public TranslationValueByKeyAndLanguageSpecification(
            Guid keyId,
            Guid languageId)
            : base(value =>
                value.KeyId == keyId &&
                value.LanguageId == languageId)
        {
        }
    }
}
