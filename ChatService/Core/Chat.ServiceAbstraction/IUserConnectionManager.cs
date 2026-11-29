using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.ServiceAbstraction
{
    public  interface IUserConnectionManager
    {
        bool AddConnection(Guid userId, string connectionId);

        bool RemoveConnection(Guid userId, string connectionId);

        bool IsOnline(Guid userId);
    }
}
