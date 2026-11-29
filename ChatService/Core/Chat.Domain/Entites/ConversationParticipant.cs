using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Domain.Entites
{
    public class ConversationParticipant : BaseEntity<Guid>
    {
        public Guid ConversationId { get; set; }

        public Guid UserId { get; set; }

        public string DisplayName { get; set; } = null!;

        public string? ProfileImageUrl { get; set; }

        public ParticipantRole Role { get; set; }

        public DateTime JoinedAt { get; set; }

        public DateTime? LeftAt { get; set; }

        public DateTime? LastReadAt { get; set; }

        public bool IsArchived { get; set; } = false;

        public DateTime? ArchivedAt { get; set; }

        public Conversation Conversation { get; set; } = null!;
    }
}
