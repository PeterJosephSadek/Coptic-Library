using CopticLibrary.BusinessLogic.Interfaces;
using CopticLibrary.Core.DTOs;
using CopticLibrary.Core.Entities;
using CopticLibrary.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;


namespace CopticLibrary.BusinessLogic.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repository;
        public AuthorService(IAuthorRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAuthorAsync(AuthorDto AuthorDto)
        {
            Author author = new Author()
            {
                AddedBy = AuthorDto.AddedBy,
                AddedOn = DateTime.Now,
                Biography = AuthorDto.Biography,
                FirstName = AuthorDto.FirstName,
                LastName = AuthorDto.LastName,
                ProfileImageURL = AuthorDto.ProfileImageURL,
            };

            // Additional business logic
             await _repository.AddAsync(author);

        }

        public Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Author> GetAuthorAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Author> UpdateAuthorAsync(int id, AuthorDto request)
        {
            throw new NotImplementedException();
        }
    }
}
