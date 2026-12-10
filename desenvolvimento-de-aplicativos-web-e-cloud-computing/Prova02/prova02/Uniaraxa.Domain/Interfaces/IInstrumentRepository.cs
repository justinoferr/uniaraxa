using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces
{
    public interface IInstrumentRepository
    {
        int Add(Instrument instrument);
        void Update(Instrument instrument);
        void Delete(int id);
        Instrument? GetById(int id);
        List<Instrument> GetAll();
        List<Instrument> GetByCategory(string category);
        List<Instrument> GetActive();
        bool CodeExists(string code, int? ignoredId = null);
    }
}