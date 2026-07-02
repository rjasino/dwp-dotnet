using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IGameRepository
    {
        Task<IEnumerable<Game>> GetAll();
        Task<Game?> GetById(int id);
        Task Create(Game game);
        Task Update(Game game);
        Task Delete(Game game);
    }
}
