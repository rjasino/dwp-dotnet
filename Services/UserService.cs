using WebApplication1.DTOs;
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

        public Task<UserDto> CreateUser(CreateUserDto user)
        {
            throw new NotImplementedException();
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
