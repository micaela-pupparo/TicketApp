using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Persistence.Configurations;

internal sealed class TicketCommentConfiguration : IEntityTypeConfiguration<TicketComment>
{
    public void Configure(EntityTypeBuilder<TicketComment> builder)
    {
        builder.ToTable("TicketComments");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Author)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(c => c.Content)
            .HasMaxLength(1000)
            .IsRequired();

        builder.HasIndex(c => c.TicketId);
        builder.HasIndex(c => c.CreatedAt);

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
