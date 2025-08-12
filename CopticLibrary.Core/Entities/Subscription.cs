using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Entities
{
    public class Subscription : BaseEntity
    {
        //public int UserId { get; set; }
        public int SubscriptionPlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
        public bool IsAutoRenew { get; set; }

        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;

    }
}
