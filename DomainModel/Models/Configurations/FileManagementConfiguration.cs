using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models.Configurations
{
    public class FileManagementConfiguration : IEntityTypeConfiguration<FileManagement>
    {
        public void Configure(EntityTypeBuilder<FileManagement> builder)
        {
            builder.HasKey(e => e.FileID).HasName("PK__FileMana__6F0F989F5B531644");

            builder.ToTable("FileManagement");

            builder.Property(e => e.Alt).HasMaxLength(50);
            builder.Property(e => e.FilePath)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(e => e.ThumbnailFile).HasMaxLength(500);
            builder.Property(e => e.UploadDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            builder.HasOne(d => d.FileType).WithMany(p => p.FileManagements)
                .HasForeignKey(d => d.FileTypeID)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FileManagement_FileType");

            builder.HasOne(d => d.Product).WithMany(p => p.FileManagements)
                .HasForeignKey(d => d.ProductID)
                .HasConstraintName("FK_FileManagement_Product");
        }
    }
}
