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
                CREATE TABLE IF NOT EXISTS Instrument (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Code TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Name TEXT NOT NULL,
                    ReleaseYear INTEGER NOT NULL,
                    Price REAL NOT NULL,
                    Active INTEGER NOT NULL
                );");
        }
    }
}