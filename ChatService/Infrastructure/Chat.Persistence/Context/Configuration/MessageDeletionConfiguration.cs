using Chat.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chat.Persistence.Context.Configuration
{
    public class MessageDeletionConfiguration : IEntityTypeConfiguration<MessageDeletion>
    {
        public void Configure(EntityTypeBuilder<MessageDeletion> builder)
        {
            builder.ToTable("MessageDeletions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.MessageId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.DeletedAt).IsRequired();

            // A user can "delete for me" a given message only once
            builder.HasIndex(x => new { x.MessageId, x.UserId }).IsUnique();

            builder.HasOne(x => x.Message)
                   .WithMany(m => m.Deletions)
                   .HasForeignKey(x => x.MessageId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
