using Dapper;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class InstrumentRepository : IInstrumentRepository
    {
        private const string SelectInstruments = "SELECT Id, Code, Category, Name, ReleaseYear, Price, Active FROM Instrument";
        private readonly string _connectionString;

        public InstrumentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqliteConnection CreateConnection() => new(_connectionString);

        public int Add(Instrument instrument)
        {
            using var connection = CreateConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO Instrument (Code, Category, Name, ReleaseYear, Price, Active)
                VALUES (@Code, @Category, @Name, @ReleaseYear, @Price, @Active);
                SELECT last_insert_rowid();", instrument);
        }

        public void Update(Instrument instrument)
        {
            using var connection = CreateConnection();
            connection.Execute(@"
                UPDATE Instrument
                SET Code = @Code, Category = @Category, Name = @Name, ReleaseYear = @ReleaseYear,
                    Price = @Price, Active = @Active
                WHERE Id = @Id;", instrument);
        }

        public void Delete(int id)
        {
            using var connection = CreateConnection();
            connection.Execute("DELETE FROM Instrument WHERE Id = @Id;", new { Id = id });
        }

        public Instrument? GetById(int id)
        {
            using var connection = CreateConnection();
            return connection.QueryFirstOrDefault<Instrument>($"{SelectInstruments} WHERE Id = @Id;", new { Id = id });
        }

        public List<Instrument> GetAll()
        {
            using var connection = CreateConnection();
            return connection.Query<Instrument>($"{SelectInstruments} ORDER BY Id;").ToList();
        }

        public List<Instrument> GetByCategory(string category)
        {
            using var connection = CreateConnection();
            return connection.Query<Instrument>($"{SelectInstruments} WHERE Category = @Category COLLATE NOCASE ORDER BY Id;", new { Category = category }).ToList();
        }

        public List<Instrument> GetActive()
        {
            using var connection = CreateConnection();
            return connection.Query<Instrument>($"{SelectInstruments} WHERE Active = 1 ORDER BY Id;").ToList();
        }

        public bool CodeExists(string code, int? ignoredId = null)
        {
            using var connection = CreateConnection();
            return connection.ExecuteScalar<bool>(
                "SELECT EXISTS (SELECT 1 FROM Instrument WHERE Code = @Code COLLATE NOCASE AND (@IgnoredId IS NULL OR Id <> @IgnoredId));",
                new { Code = code.Trim(), IgnoredId = ignoredId });
        }
    }
}