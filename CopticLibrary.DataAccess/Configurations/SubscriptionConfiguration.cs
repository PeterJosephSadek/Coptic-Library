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
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartDate)
                .IsRequired()
                .HasColumnType("datetime");

            builder.Property(x => x.EndDate)
                .IsRequired()
                .HasColumnType("datetime");

            builder.HasOne(x=>x.SubscriptionPlan)
                .WithMany(x=>x.Subscriptions)
                .HasForeignKey(b => b.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
