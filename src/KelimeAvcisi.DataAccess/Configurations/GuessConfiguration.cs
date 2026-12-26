using KelimeAvcisi.Entity.Constants;
using KelimeAvcisi.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KelimeAvcisi.DataAccess.Configurations;

public class GuessConfiguration : IEntityTypeConfiguration<Guess>
{
    public void Configure(EntityTypeBuilder<Guess> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.GuessText)
            .HasMaxLength(GameConstants.WordLength)
            .IsRequired();

        builder.Property(g => g.ResultCode)
            .HasMaxLength(GameConstants.WordLength)
            .IsRequired();

        builder.Property(g => g.AttemptNumber)
            .IsRequired();

        builder.HasOne(g => g.GameSession)
            .WithMany(gs => gs.Guesses)
            .HasForeignKey(g => g.GameSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
