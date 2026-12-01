using System.Data;
using Microsoft.Data.SqlClient;

namespace ClientAuthentication;

public class SqlServerClientSourceAuthenticationHandler : IClientSourceAuthenticationHandler, IDisposable
{
    private readonly string _connectionString;
    private readonly SqlConnection _connection;

    private bool _disposed = false;

    public SqlServerClientSourceAuthenticationHandler(string connectionString)
    {
        _connectionString = connectionString;
        _connection = new SqlConnection(_connectionString);
    }

    public bool Validate(string clientSource)
    {
        try
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            using var command = new SqlCommand(@"
            SELECT TOP 1 1
            FROM ClientSources
            WHERE clientId = @ClientSource
                AND GETDATE() >= ValidFrom
                AND GETDATE() <= ValidTo
                AND IsEnabled = 1
            ", _connection);

            command.Parameters.AddWithValue("@ClientSource", clientSource);

            using var reader = command.ExecuteReader();

            return reader.HasRows;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error validating client source: {ex.Message}");
            return false;
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                if (_connection.State == ConnectionState.Open)
                {
                    _connection.Close();
                }
                _connection.Dispose();
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}