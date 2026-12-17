using Microsoft.Data.Sqlite;

public class StorageTests
{
    [Fact]
    public void Save_IncrementsCount()
    {
        var dbPath = Path.GetTempFileName();
        try
        {
            var storage = new Storage(dbPath);
            Assert.Equal(0, storage.Count());

            storage.Save(new CheckResult("https://example.com", true, 200, 50, null, DateTime.UtcNow));

            Assert.Equal(1, storage.Count());
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(dbPath);
        }
    }
    [Fact]
    public void Save_HandlesOfflineErrorResult()
    {
        var dbPath = Path.GetTempFileName();
        try
        {
            var storage = new Storage(dbPath);
            Assert.Equal(0, storage.Count());

            storage.Save(new CheckResult("https://example.com", false, null, 50, "Connection Refused", DateTime.UtcNow));

            Assert.Equal(1, storage.Count());
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(dbPath);
        }
    }
}
