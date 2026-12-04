using Npgsql;

namespace pr3_2.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Host=localhost;Port=5432;Database=pr3_1;Username=postgres;Password=1111";

        public static NpgsqlConnection GetConnection()
        {
            NpgsqlConnection connection = new NpgsqlConnection(ConnectionString);
            return connection;
        }
    }
}
