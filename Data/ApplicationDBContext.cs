using Npgsql;
public class ApplicationDBContext
{
    private readonly string connString = "Host=localhost;Port=5432;Database=habit;Username=postgres;Password=2345";
    public NpgsqlConnection Connection() => new NpgsqlConnection(connString);
}