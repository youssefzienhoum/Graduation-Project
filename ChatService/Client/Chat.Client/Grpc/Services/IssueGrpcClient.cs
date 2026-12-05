using Chat.Client.Grpc.ServiceAbstraction;
using Chat.Shared.DTOS.Client;
using IssueClient.Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Client.Grpc.Services
{

    public class IssueGrpcClient(IssueGrpcService.IssueGrpcServiceClient client) : IIssueGrpcClient
    {
        public async Task<IssueChatInfoDto?> GetIssueChatInfoAsync(Guid issueId, CancellationToken ct = default)
        {
            var response = await client.GetIssueChatInfoAsync(
                new GetIssueChatInfoRequest { IssueId = issueId.ToString() },cancellationToken: ct);

            if (!response.Exists)
                return null;

            // Empty string = no expert assigned yet
            Guid? expertId = Guid.TryParse(response.AssignedExpertId, out var parsed)
                ? parsed
                : null;

            return new IssueChatInfoDto(
                Guid.Parse(response.IssueId),
                Guid.Parse(response.FarmerId),
                expertId);
        }
    }
}