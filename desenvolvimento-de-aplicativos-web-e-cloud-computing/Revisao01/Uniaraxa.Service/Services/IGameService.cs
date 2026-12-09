using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services
{
    public interface IGameService
    {
        Game Add(Game game);
        Game Update(int id, Game game);
        void Delete(int id);
        Game GetById(int id);
        List<Game> GetAll();
        List<Game> GetByGenre(string genre);
        List<Game> GetActive();
        List<Game> GetByPriceRange(decimal minimumPrice, decimal maximumPrice);
    }
}
