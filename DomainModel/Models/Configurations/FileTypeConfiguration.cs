using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models.Configurations
{
    public class FileTypeConfiguration : IEntityTypeConfiguration<FileType>
    {
        public void Configure(EntityTypeBuilder<FileType> builder)
        {
            builder.HasKey(e => e.FileTypeID).HasName("PK__FileType__0896767EC643F8A8");

            builder.ToTable("FileType");

            builder.Property(e => e.Description).HasMaxLength(4000);
            builder.Property(e => e.FileTypeExtensions)
                .IsRequired()
                .HasMaxLength(1000);
            builder.Property(e => e.FileTypeName)
                .IsRequired()
                .HasMaxLength(250);
        }
    }
}
