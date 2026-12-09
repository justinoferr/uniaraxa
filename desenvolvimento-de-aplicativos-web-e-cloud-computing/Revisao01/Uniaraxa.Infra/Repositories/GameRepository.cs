using Dapper;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class GameRepository : IGameRepository
    {
        private const string SelectGames = "SELECT Id, Title, Genre, ReleaseYear, Developer, Price, Active FROM Game";
        private readonly string _connectionString;

        public GameRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqliteConnection CreateConnection() => new(_connectionString);

        public int Add(Game game)
        {
            using var connection = CreateConnection();
            return connection.ExecuteScalar<int>(@"
                INSERT INTO Game (Title, Genre, ReleaseYear, Developer, Price, Active)
                VALUES (@Title, @Genre, @ReleaseYear, @Developer, @Price, @Active);
                SELECT last_insert_rowid();", game);
        }

        public void Update(Game game)
        {
            using var connection = CreateConnection();
            connection.Execute(@"
                UPDATE Game
                SET Title = @Title, Genre = @Genre, ReleaseYear = @ReleaseYear,
                    Developer = @Developer, Price = @Price, Active = @Active
                WHERE Id = @Id;", game);
        }

        public void Delete(int id)
        {
            using var connection = CreateConnection();
            connection.Execute("DELETE FROM Game WHERE Id = @Id;", new { Id = id });
        }

        public Game? GetById(int id)
        {
            using var connection = CreateConnection();
            return connection.QueryFirstOrDefault<Game>($"{SelectGames} WHERE Id = @Id;", new { Id = id });
        }

        public List<Game> GetAll()
        {
            using var connection = CreateConnection();
            return connection.Query<Game>($"{SelectGames} ORDER BY Id;").ToList();
        }

        public List<Game> GetByGenre(string genre)
        {
            using var connection = CreateConnection();
            return connection.Query<Game>($"{SelectGames} WHERE Genre = @Genre COLLATE NOCASE ORDER BY Id;", new { Genre = genre }).ToList();
        }

        public List<Game> GetActive()
        {
            using var connection = CreateConnection();
            return connection.Query<Game>($"{SelectGames} WHERE Active = 1 ORDER BY Id;").ToList();
        }

        public List<Game> GetByPriceRange(decimal minimumPrice, decimal maximumPrice)
        {
            using var connection = CreateConnection();
            return connection.Query<Game>(
                $"{SelectGames} WHERE Price BETWEEN @MinimumPrice AND @MaximumPrice ORDER BY Price;",
                new { MinimumPrice = minimumPrice, MaximumPrice = maximumPrice }).ToList();
        }

        public bool TitleExists(string title, int? ignoredId = null)
        {
            using var connection = CreateConnection();
            return connection.ExecuteScalar<bool>(
                "SELECT EXISTS (SELECT 1 FROM Game WHERE Title = @Title COLLATE NOCASE AND (@IgnoredId IS NULL OR Id <> @IgnoredId));",
                new { Title = title.Trim(), IgnoredId = ignoredId });
        }
    }
}
