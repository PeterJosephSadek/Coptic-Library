using CopticLibrary.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.DataAccess.Configurations
{
    internal class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {

            // Primary Key
            builder.HasKey(b => b.Id);

            // Title - nvarchar(255), required
            builder.Property(b => b.Title)
                   .IsRequired()
                   .HasMaxLength(255);

            // AuthorId - required
            builder.Property(b => b.AuthorId)
                   .IsRequired();

            // Description - TEXT (mapped as string in EF)
            builder.Property(b => b.Description)
                   .HasColumnType("text");

            // CoverImageUrl - varchar(500)
            builder.Property(b => b.CoverImageURL)
                   .HasMaxLength(500)
                   .IsUnicode(false); // varchar instead of nvarchar

            // PublishedDate - date
            builder.Property(b => b.PublishedDate)
                   .HasColumnType("date");

            // ContentText - nvarchar(MAX)
            builder.Property(b => b.ContentText)
                   .HasColumnType("nvarchar(max)");

            // Relationship (Book → Author)
            builder.HasOne(b => b.Author)
                   .WithMany(a => a.Books)
                   .HasForeignKey(b => b.AuthorId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
