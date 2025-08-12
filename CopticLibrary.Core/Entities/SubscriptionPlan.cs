using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Entities
{
    public class SubscriptionPlan : BaseEntity
    {
        public string PlanName { get; set; } = null!;
        public int DurationDate { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }

        public ICollection<Subscription>? Subscriptions { get; set; }
    }
}
