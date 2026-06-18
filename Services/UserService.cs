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

        public async Task DeleteUser(int id)
        {
            var user = await _repo.GetById(id);
            if (user == null)
                throw new Exception($"User with id {id} not found");
            await _repo.Delete(user);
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

        public async Task<UserDto> GetById(int id)
        {
            var results = await _repo.GetById(id);
            results = results ?? throw new Exception($"User with id {id} not found");
            return new UserDto
            {
                Id = results.Id,
                Username = results.Username,
                Email = results.Email,
                LastName = results.LastName,
                FirstName = results.FirstName,
                DateOfBirth = results.DateOfBirth,
                ContactNumber = results.ContactNumber
            };
        }

        public async Task UpdateUser(UpdateUserDto user)
        {
            var userEntity = new User
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Password = user.Password,
                LastName = user.LastName,
                FirstName = user.FirstName,
                DateOfBirth = user.DateOfBirth,
                ContactNumber = user.ContactNumber
            };
            await _repo.Update(userEntity);
        }
    }
}
