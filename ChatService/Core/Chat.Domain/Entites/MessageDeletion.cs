using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Domain.Entites
{
    public class MessageDeletion : BaseEntity<Guid>
    {
        public Guid MessageId { get; set; }

        public Guid UserId { get; set; }

        public DateTime DeletedAt { get; set; }

        public Message Message { get; set; } = null!;
    }
}
