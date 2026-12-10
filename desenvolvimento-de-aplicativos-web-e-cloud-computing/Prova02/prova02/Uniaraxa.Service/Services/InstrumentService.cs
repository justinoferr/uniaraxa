using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Exceptions;

namespace Uniaraxa.Service.Services
{
    public class InstrumentService : IInstrumentService
    {
        private readonly IInstrumentRepository _instrumentRepository;

        public InstrumentService(IInstrumentRepository instrumentRepository)
        {
            _instrumentRepository = instrumentRepository;
        }

        public Instrument Add(Instrument instrument)
        {
            EnsureUniqueCode(instrument.Code);
            instrument.Id = _instrumentRepository.Add(instrument);
            return instrument;
        }

        public Instrument Update(int id, Instrument instrument)
        {
            GetById(id);
            EnsureUniqueCode(instrument.Code, id);
            instrument.Id = id;
            _instrumentRepository.Update(instrument);
            return instrument;
        }

        public void Delete(int id)
        {
            GetById(id);
            _instrumentRepository.Delete(id);
        }

        public Instrument GetById(int id)
        {
            return _instrumentRepository.GetById(id) ?? throw new NotFoundException($"Instrument {id} not found.");
        }

        public List<Instrument> GetAll() => _instrumentRepository.GetAll();

        public List<Instrument> GetByCategory(string category) => _instrumentRepository.GetByCategory(category);

        public List<Instrument> GetActive() => _instrumentRepository.GetActive();

        private void EnsureUniqueCode(string code, int? ignoredId = null)
        {
            if (_instrumentRepository.CodeExists(code, ignoredId))
            {
                throw new BusinessRuleException($"An instrument coded '{code}' already exists.");
            }
        }
    }
}