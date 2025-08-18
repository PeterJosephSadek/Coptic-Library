using CopticLibrary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Interfaces
{
    public interface ISubscriptionRepository
    {
        Task<IEnumerable<Subscription>> GetAllAsync();

        Task<Subscription?> GetByIdAsync(int id);

        Task AddAsync(Subscription subscription);

        Task UpdateAsync(Subscription subscription);
        Task SoftDeleteAsync(int id);
    }
}
