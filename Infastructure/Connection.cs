using Npgsql;

namespace Infastructure;

public class ConDb
{
    private string _conn;
    public ConDb() { }
    public ConDb(string conn)
    {
        _conn = conn;
    }
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(_conn);
    }
}