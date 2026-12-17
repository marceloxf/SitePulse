using Microsoft.Data.Sqlite;

public class Storage
{
    private readonly string _connectionString;

    public Storage(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
        Initialize();
    }

    private void Initialize()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          CREATE TABLE IF NOT EXISTS checks (
                              id INTEGER PRIMARY KEY AUTOINCREMENT,
                              url TEXT NOT NULL,
                              is_up INTEGER NOT NULL,
                              status_code INTEGER,
                              latency_ms INTEGER NOT NULL,
                              error TEXT,
                              checked_at_utc TEXT NOT NULL
                          );
                          """;
        cmd.ExecuteNonQuery();
    }

    public void Save(CheckResult r)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          INSERT INTO checks (url, is_up, status_code, latency_ms, error, checked_at_utc)
                          VALUES ($url, $isUp, $statusCode, $latencyMs, $error, $checkedAt);
                          """;
        cmd.Parameters.AddWithValue("$url", r.Url);
        cmd.Parameters.AddWithValue("$isUp", r.IsUp ? 1 : 0);
        cmd.Parameters.AddWithValue("$statusCode", (object?)r.StatusCode ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$latencyMs", r.LatencyMs);
        cmd.Parameters.AddWithValue("$error", (object?)r.Error ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$checkedAt", r.CheckedAtUtc.ToString("O"));
        cmd.ExecuteNonQuery();
    }
    
    public long Count()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM checks;";
        return (long)(cmd.ExecuteScalar() ?? 0L);
    }
}