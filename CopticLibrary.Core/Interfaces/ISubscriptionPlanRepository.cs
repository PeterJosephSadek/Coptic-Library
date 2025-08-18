using CopticLibrary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Interfaces
{
    public interface ISubscriptionPlanRepository
    {
        Task<IEnumerable<SubscriptionPlan>> GetAllAsync();

        Task<SubscriptionPlan?> GetByIdAsync(int id);

        Task AddAsync(SubscriptionPlan subscriptionPlan);

        Task UpdateAsync(SubscriptionPlan subscriptionPlan);
        Task SoftDeleteAsync(int id);
    }
}
