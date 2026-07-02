using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _repo;

        public GameService(IGameRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateGame(CreateGameDTO game)
        {
            var gameEntity = new Game
            {
                Title = game.Title,
                Slug = game.Slug,
                Developer = game.Developer,
                ReleaseYear = game.ReleaseYear,
                GameType = game.GameType,
                Artworks = game.Artworks ?? [],
                Platforms = game.Platforms ?? [],
                Genre = game.Genre ?? [],
                CreatedAt = DateTime.UtcNow
            };

            await _repo.Create(gameEntity);
        }

        public async Task DeleteGame(int id)
        {
            var game = await _repo.GetById(id);
            if (game == null)
                throw new Exception($"Game with id {id} not found");
            await _repo.Delete(game);
        }

        public async Task<List<GameDTO>> GetAll()
        {
            var results = await _repo.GetAll();
            return results.Select(g => new GameDTO
            {
                Id = g.Id,
                Artworks = g.Artworks,
                GameType = g.GameType,
                Title = g.Title,
                Slug = g.Slug,
                Platforms = g.Platforms,
                Genre = g.Genre,
                Developer = g.Developer,
                ReleaseYear = g.ReleaseYear,
                CreatedAt = g.CreatedAt,
                UpdatedAt = g.UpdatedAt
            }).ToList();
        }

        public async Task<GameDTO> GetById(int id)
        {
            var result = await _repo.GetById(id);
            result = result ?? throw new Exception($"Game with id {id} not found");
            return new GameDTO
            {
                Id = result.Id,
                Artworks = result.Artworks,
                GameType = result.GameType,
                Title = result.Title,
                Slug = result.Slug,
                Platforms = result.Platforms,
                Genre = result.Genre,
                Developer = result.Developer,
                ReleaseYear = result.ReleaseYear,
                CreatedAt = result.CreatedAt,
                UpdatedAt = result.UpdatedAt
            };
        }

        public async Task UpdateGame(UpdateGameDTO game)
        {
            var existing = await _repo.GetById(game.Id);
            if (existing == null)
                throw new Exception($"Game with id {game.Id} not found");

            existing.Title = game.Title;
            existing.Slug = game.Slug;
            existing.Developer = game.Developer;
            existing.ReleaseYear = game.ReleaseYear;
            existing.GameType = game.GameType;
            existing.Artworks = game.Artworks ?? [];
            existing.Platforms = game.Platforms ?? [];
            existing.Genre = game.Genre ?? [];
            existing.UpdatedAt = DateTime.UtcNow;

            await _repo.Update(existing);
        }
    }
}
