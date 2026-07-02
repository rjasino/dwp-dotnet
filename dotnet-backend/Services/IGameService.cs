using WebApplication1.DTOs;

namespace WebApplication1.Services
{
    public interface IGameService
    {
        Task<List<GameDTO>> GetAll();
        Task<GameDTO> GetById(int id);
        Task CreateGame(CreateGameDTO game);
        Task UpdateGame(UpdateGameDTO game);
        Task DeleteGame(int id);
    }
}
