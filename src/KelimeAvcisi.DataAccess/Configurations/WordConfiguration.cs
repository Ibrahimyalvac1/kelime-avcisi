using KelimeAvcisi.Entity.Constants;
using KelimeAvcisi.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KelimeAvcisi.DataAccess.Configurations;

public class WordConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Text)
            .HasMaxLength(GameConstants.WordLength)
            .IsRequired();

        builder.HasIndex(w => w.Text)
            .IsUnique();

        builder.Property(w => w.Difficulty)
            .IsRequired();
    }
}
