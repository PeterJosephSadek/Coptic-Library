using CopticLibrary.Core.Entities;
using CopticLibrary.Core.Interfaces;
using CopticLibrary.DataAccess.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.DataAccess.Repositories
{
    public class SubscriptionPlanRepository : ISubscriptionPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public SubscriptionPlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(SubscriptionPlan subscriptionPlan)
        {
            await _context.AddAsync(subscriptionPlan);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<SubscriptionPlan>> GetAllAsync()
        {
            return await _context.SubscriptionPlans.ToListAsync();
        }

        public async Task<SubscriptionPlan?> GetByIdAsync(int id)
        {
            return await _context.SubscriptionPlans.FindAsync(id);
        }

        public async Task SoftDeleteAsync(int id)
        {
            var subscription = await _context.SubscriptionPlans.FindAsync(id);
            if (subscription != null)
            {
                subscription.IsDeleted = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(SubscriptionPlan subscriptionPlan)
        {
            _context.Update(subscriptionPlan);
            await _context.SaveChangesAsync();
        }
    }
}
