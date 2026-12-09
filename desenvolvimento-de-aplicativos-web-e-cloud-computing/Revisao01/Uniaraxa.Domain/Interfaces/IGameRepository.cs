using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IGameRepository
    {
        int Add(Game game);
        void Update(Game game);
        void Delete(int id);
        Game? GetById(int id);
        List<Game> GetAll();
        List<Game> GetByGenre(string genre);
        List<Game> GetActive();
        List<Game> GetByPriceRange(decimal minimumPrice, decimal maximumPrice);
        bool TitleExists(string title, int? ignoredId = null);
    }
}
