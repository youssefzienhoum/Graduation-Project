
using Chat.Client.Grpc.ServiceAbstraction;
using Chat.Shared.DTOS.Client;
using UserClient.Grpc;

namespace Chat.Client.Grpc.Services
{
    public class UserGrpcClient(
        UserGrpcService.UserGrpcServiceClient client)
        : IUserGrpcClient
    {
        public async Task<IReadOnlyDictionary<Guid, UserInfoDto>>
            GetUsersByIdsAsync(
                IEnumerable<Guid> userIds,
                CancellationToken ct)
        {
            var ids = userIds.Distinct().ToList();

            if (ids.Count == 0)
                return new Dictionary<Guid, UserInfoDto>();

            var request = new GetUsersByIdsRequest();

            request.UserIds.AddRange(
                ids.Select(id => id.ToString()));

            var response = await client.GetUsersByIdsAsync(
                request,
                cancellationToken: ct);

            return response.Users
                .Select(user => new UserInfoDto(
                    Guid.Parse(user.Id),
                    user.FullName,
                    user.ProfileImageUrl))
                .ToDictionary(user => user.UserId);
        }
    }
}
