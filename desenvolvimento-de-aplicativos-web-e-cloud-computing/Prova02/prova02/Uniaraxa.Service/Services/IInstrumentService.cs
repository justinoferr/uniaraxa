using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services
{
    public interface IInstrumentService
    {
        Instrument Add(Instrument instrument);
        Instrument Update(int id, Instrument instrument);
        void Delete(int id);
        Instrument GetById(int id);
        List<Instrument> GetAll();
        List<Instrument> GetByCategory(string category);
        List<Instrument> GetActive();
    }
}