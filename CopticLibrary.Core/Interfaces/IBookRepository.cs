using CopticLibrary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Interfaces
{
    public interface IBookRepository
    {
        // Get all books
        Task<IEnumerable<Book>> GetAllAsync();

        // Get book by ID
        Task<Book?> GetByIdAsync(int id);

        // Add new book
        Task AddAsync(Book book);

        Task UpdateAsync(Book book);
        Task SoftDeleteAsync(int id);
    }
}
