using CopticLibrary.Core.DTOs;
using CopticLibrary.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CopticLibrary.BusinessLogic.Interfaces
{
    public interface IAuthorService
    {
        Task CreateAuthorAsync(AuthorDto AuthorDto);
        Task<Author> UpdateAuthorAsync(int id, AuthorDto request);
        Task<Author> GetAuthorAsync(int id);
        Task<IEnumerable<Author>> GetAllAuthorsAsync();
    }
}
