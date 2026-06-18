using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateUser(CreateUserDto user)
        {
            var userEntity = new User
            {
                Username = user.Username,
                Email = user.Email,
                Password = user.Password,
                LastName = user.LastName,
                FirstName = user.FirstName,
                DateOfBirth = user.DateOfBirth,
                ContactNumber = user.ContactNumber
            };
            
            await _repo.Create(userEntity);    
        }

        public void DeleteUser(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<UserDto>> GetAll()
        {
            var results = await _repo.GetAll();
            return results.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                LastName = u.LastName,
                FirstName = u.FirstName,
                DateOfBirth = u.DateOfBirth,
                ContactNumber = u.ContactNumber
            }).ToList();
        }

        public Task<UserDto> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<UserDto> UpdateUser(int id, UpdateUserDto user)
        {
            throw new NotImplementedException();
        }
    }
}
