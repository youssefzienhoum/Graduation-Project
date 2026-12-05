using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Issue.Service.Specifications.Grpc
{
    public  class IssueByIdSpecification : BaseSpecification<Domain.Entities.Issue.Issue>
    {
        public IssueByIdSpecification(Guid id) : base(p => p.Id == id) { }
    }
}
