using WebApplication1.DTOs;

namespace WebApplication1.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAll();
        Task<UserDto> GetById(int id);
        Task<UserDto> CreateUser(CreateUserDto user);
        Task<UserDto> UpdateUser(int id, UpdateUserDto user);
        void DeleteUser(int id);
    }
}
