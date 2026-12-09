using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Exceptions;

namespace Uniaraxa.Service.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public Game Add(Game game)
        {
            EnsureUniqueTitle(game.Title);
            game.Id = _gameRepository.Add(game);
            return game;
        }

        public Game Update(int id, Game game)
        {
            GetById(id);
            EnsureUniqueTitle(game.Title, id);
            game.Id = id;
            _gameRepository.Update(game);
            return game;
        }

        public void Delete(int id)
        {
            GetById(id);
            _gameRepository.Delete(id);
        }

        public Game GetById(int id)
        {
            return _gameRepository.GetById(id) ?? throw new NotFoundException($"Game {id} not found.");
        }

        public List<Game> GetAll() => _gameRepository.GetAll();

        public List<Game> GetByGenre(string genre) => _gameRepository.GetByGenre(genre);

        public List<Game> GetActive() => _gameRepository.GetActive();

        public List<Game> GetByPriceRange(decimal minimumPrice, decimal maximumPrice)
        {
            if (minimumPrice < 0 || minimumPrice > maximumPrice)
            {
                throw new BusinessRuleException("Invalid price range.");
            }
            return _gameRepository.GetByPriceRange(minimumPrice, maximumPrice);
        }

        private void EnsureUniqueTitle(string title, int? ignoredId = null)
        {
            if (_gameRepository.TitleExists(title, ignoredId))
            {
                throw new BusinessRuleException($"A game titled '{title}' already exists.");
            }
        }
    }
}
