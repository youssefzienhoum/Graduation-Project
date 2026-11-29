using Chat.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Shared.DTOS.Message
{
    public record MessagePreviewResponse(
      Guid Id,
      Guid SenderId,
      MessageType Type,
      string? Content,
      DateTime SentAt
  );
}
