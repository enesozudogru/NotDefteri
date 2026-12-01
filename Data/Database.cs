using Microsoft.Data.Sqlite;

namespace NotDefteri.Data;

public static class Database
{
    public const string ConnectionString = "Data Source=notlar.db";

    public static void Initialize()
    {
        // TODO [Seviye 3 - DB]: SqliteConnection aç ve Notes tablosunu yoksa oluştur.
        // İpucu: CREATE TABLE IF NOT EXISTS Notes (Id INTEGER PRIMARY KEY AUTOINCREMENT, Title TEXT, Content TEXT, Category INTEGER, Priority INTEGER, IsPinned INTEGER, CreatedAt TEXT)
        // İpucu: using var conn = new SqliteConnection(ConnectionString); conn.Open();
    }
}
