using CopticLibrary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.Core.Interfaces
{
    internal interface IBookRepository
    {
        // Get all books
        Task<IEnumerable<Book>> GetAllAsync();

        // Get book by ID
        Task<Book?> GetByIdAsync(int id);

        // Add new book
        Task AddAsync(Book book);

        // Update book
        void Update(Book book);

        // Delete book
        void Remove(Book book);
    }
}
