using Chat.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Shared.DTOS.Message
{
    public record UploadAttachmentResponse(
    Guid AttachmentId,
    string FileName,
    string FileUrl,
    string ContentType,
    long FileSize,
    AttachmentType Type,
    int? DurationSeconds
);
}
