using Localization.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Localization.Service.Specifications.LanguageSpecification
{
    public  class AllLanguagesSpecification : BaseSpecification<Language>
    {
        public AllLanguagesSpecification()
            : base(language => true)
        {
            AddOrderBy(language => language.Name);
        }
    }
}
