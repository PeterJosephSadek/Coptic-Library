using CopticLibrary.Core.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.DataAccess.Configurations
{
    internal class SubscriptionPlansConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
    {
        public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(x => x.PlanName)
                .IsRequired()
                .HasColumnType("nvarchar(100)");

            builder.Property(x => x.DurationDate)
                .HasColumnType("int");

            builder.Property(x=>x.Price)
                   .HasColumnType("decimal(10,2)");

            builder.Property(x => x.Description)
                    .HasColumnType("text");

            builder.HasMany(x => x.Subscriptions)
                   .WithOne(x => x.SubscriptionPlan)
                   .HasForeignKey(x => x.SubscriptionPlan.Id)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
