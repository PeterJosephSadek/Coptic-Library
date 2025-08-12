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
    internal class AuthorConfigurations : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x=>x.FirstName)
                .IsRequired()
                .HasColumnType("nvarchar(100)");

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasColumnType("nvarchar(100)");

            builder.Property(x => x.Biography)
                 .HasColumnType("text");

            builder.Property(x => x.ProfileImageURL)
                .HasColumnType("varchar(500)");

            builder.HasMany(x=>x.Books)
                    .WithOne(x=>x.Author)
                    .HasForeignKey(x=>x.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
