using KelimeAvcisi.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KelimeAvcisi.DataAccess.Configurations;

public class GameSessionConfiguration : IEntityTypeConfiguration<GameSession>
{
    public void Configure(EntityTypeBuilder<GameSession> builder)
    {
        builder.HasKey(gs => gs.Id);

        builder.Property(gs => gs.UserId)
            .IsRequired();

        builder.HasOne(gs => gs.User)
            .WithMany(u => u.GameSessions)
            .HasForeignKey(gs => gs.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(gs => gs.Word)
            .WithMany(w => w.GameSessions)
            .HasForeignKey(gs => gs.WordId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
