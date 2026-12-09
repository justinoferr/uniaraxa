using Dapper;
using Microsoft.Data.Sqlite;

namespace Uniaraxa.Infra.Context
{
    public static class DatabaseInitializer
    {
        public static void Initialize(string connectionString)
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Execute(@"
                CREATE TABLE IF NOT EXISTS Game (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Genre TEXT NOT NULL,
                    ReleaseYear INTEGER NOT NULL,
                    Developer TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Active INTEGER NOT NULL
                );");
        }
    }
}
