using Chat.ServiceAbstraction;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Service.Services
{
    public class UserConnectionManager : IUserConnectionManager
    {
        private readonly ConcurrentDictionary<Guid, HashSet<string>> _connections = new();
        private readonly object _lock = new();
        public bool AddConnection(Guid userId, string connectionId)
        {
            if (!_connections.TryGetValue(userId, out var connections))
            {
                connections = new HashSet<string>();
                _connections[userId] = connections;
            }

            var wasOffline = connections.Count == 0;

            connections.Add(connectionId);

            return wasOffline;
        }

        public bool IsOnline(Guid userId)
        {
            return _connections.TryGetValue(userId, out var connections) && connections.Count > 0;
        }

        public bool RemoveConnection(Guid userId, string connectionId)
        {
            lock (_lock)
            {
                if (!_connections.TryGetValue(userId, out var connections))
                    return false;

                connections.Remove(connectionId);

                if (connections.Count == 0)
                {
                    _connections.TryRemove(userId, out _);
                    return true;
                }

                return false;
            }
        }
    }
}
