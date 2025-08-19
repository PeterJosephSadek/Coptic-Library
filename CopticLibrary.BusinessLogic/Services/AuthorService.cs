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

        public async Task CreateAuthorAsync(CreateAuthorDto createAuthorDto)
        {
            Author author = new Author()
            {
                AddedBy = createAuthorDto.AddedBy,
                AddedOn = DateTime.Now,
                Biography = createAuthorDto.Biography,
                FirstName = createAuthorDto.FirstName,
                LastName = createAuthorDto.LastName,
                ProfileImageURL = createAuthorDto.ProfileImageURL,
            };

            await _repository.AddAsync(author);
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAuthorsAsync()
        {
            var authors = await _repository.GetAllAsync();

            return authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName,
                Biography = a.Biography,
                ProfileImageURL = a.ProfileImageURL
            });

        }

        public async Task<IEnumerable<AuthorDetailsDto>> GetAllAuthorsDetaildAsync()
        {
            var authors = await _repository.GetAllAsync();

            return authors.Select(a => new AuthorDetailsDto
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName,
                Biography = a.Biography,
                ProfileImageURL = a.ProfileImageURL,
                AddedBy = a.AddedBy,
                AddedOn = a.AddedOn,
            });

        }

        public async Task<AuthorDto> GetAuthorAsync(int id)
        {
            Author? author = await _repository.GetByIdAsync(id);

            if (author == null)
                throw new Exception($"Author with Id {id} was not found.");

            AuthorDto authorDto = new AuthorDto()
            {
                Id = author.Id,
                Biography = author.Biography,
                FirstName = author.FirstName,
                LastName = author.LastName,
                ProfileImageURL = author.ProfileImageURL,
                Books = author.Books ?? Enumerable.Empty<Book>()
            };

            return authorDto;
        }

        public async Task<AuthorDetailsDto> GetDetailedAuthorAsync(int id)
        {
            Author? author = await _repository.GetByIdAsync(id);

            if (author == null)
                throw new Exception($"Author with Id {id} was not found.");

            AuthorDetailsDto AuthorDetailsDto = new AuthorDetailsDto()
            {
                Id = author.Id,
                AddedBy = author.AddedBy,
                AddedOn = author.AddedOn,
                Biography = author.Biography,
                FirstName = author.FirstName,
                LastName = author.LastName,
                ProfileImageURL = author.ProfileImageURL,
                Books = author.Books ?? Enumerable.Empty<Book>()
            };

            return AuthorDetailsDto;
        }

        public async Task UpdateAuthorAsync(int id, AuthorDto authorDto)
        {
            Author? author = await _repository.GetByIdAsync(id);

            if (author == null)
                throw new Exception($"Author with Id {id} was not found.");

            author.FirstName = authorDto.FirstName;
            author.LastName = authorDto.LastName;
            author.Biography = authorDto.Biography;
            author.ProfileImageURL = authorDto.ProfileImageURL;

            await _repository.UpdateAsync(author);

        }
    }
}
