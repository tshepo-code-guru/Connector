using Connect.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Connect.Data.Configurations;

public class UserPhotoConfiguration : IEntityTypeConfiguration<UserPhoto>
{
    public void Configure(EntityTypeBuilder<UserPhoto> builder)
    {
        builder.ToTable("UserPhotos");
        builder.HasKey(p => p.UserPhotoId);

        builder.Property(p => p.ImageUrl).HasMaxLength(1000).IsRequired();
        builder.Property(p => p.SortOrder).HasDefaultValue((byte)1);
        builder.Property(p => p.UploadedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable(t => t.HasCheckConstraint("CK_UserPhotos_SortOrder", "[SortOrder] BETWEEN 1 AND 6"));

        builder.HasIndex(p => p.UserId);

        builder.HasOne(p => p.User)
               .WithMany(u => u.Photos)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
