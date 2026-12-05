using Grpc.Core;
using GrpcIssueService.Protos;
using Issue.Domain.Contract;
using Issue.Domain.Entities.Issue;
using Issue.Service.Specifications.Grpc;
using IssueEntity = Issue.Domain.Entities.Issue.Issue;


namespace GrpcIssueService.Services
{
    public class IssueGrpcServiceImpl(IUnitOfWork unitOfWork,
    ILogger<IssueGrpcServiceImpl> logger)
    : IssueGrpcService.IssueGrpcServiceBase
    {
        // Inject the existing Issue repository / UnitOfWork
        public override async Task<GetIssueChatInfoResponse> GetIssueChatInfo(
               GetIssueChatInfoRequest request,
               ServerCallContext context)
        {
            // 1. Parse IssueId
            if (!Guid.TryParse(request.IssueId, out var issueId) || issueId == Guid.Empty)
            {
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument,
                    "issue_id must be a valid non-empty GUID."));
            }

            // 2. Find the Issue with the existing repository / UnitOfWork
            var issue = await unitOfWork
                .GetRepository<IssueEntity, Guid>()
                .GetByIdAsync(new IssueByIdSpecification(issueId), context.CancellationToken);

            // 3. Not found -> exists = false (ChatService decides what to do)
            if (issue is null)
            {
                logger.LogInformation("Chat info requested for missing issue {IssueId}", issueId);
                return new GetIssueChatInfoResponse { Exists = false };
            }

            // 4. Farmer = ReporterId, Expert = AssignedExpertId (empty if none)
            return new GetIssueChatInfoResponse
            {
                Exists = true,
                IssueId = issue.Id.ToString(),
                FarmerId = issue.ReporterId.ToString(),
                AssignedExpertId = issue.AssignedExpertId?.ToString() ?? string.Empty
            };
        }
    }
}
