using Grpc.Core;

namespace GrpcIssueService.Services
{
    public class IssueGrpcService
    : IssueGrpcServiceBase
    {
        // Inject the existing Issue repository / UnitOfWork

        public override async Task<GetIssueChatInfoResponse>
            GetIssueChatInfo(
                GetIssueChatInfoRequest request,
                ServerCallContext context)
        {
            // 1. Parse IssueId
            // 2. Find Issue using existing repository
            // 3. Return NotFound if it doesn't exist
            // 4. Return FarmerId and AssignedExpertId
        }
    }
}
