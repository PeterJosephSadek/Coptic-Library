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
        //For Dashboard
        Task CreateAuthorAsync(CreateAuthorDto createAuthorDto);

        //For Dashboard
        Task UpdateAuthorAsync(int id, AuthorDto request);

        //For API
        Task<AuthorDetailsDto> GetDetailedAuthorAsync(int id);

        //For API
        Task<AuthorDto> GetAuthorAsync(int id);

        //For API
        Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync();

        //For Dashboard
        Task<IEnumerable<AuthorDetailsDto>> GetAllAuthorsDetaildAsync();
    }
}
