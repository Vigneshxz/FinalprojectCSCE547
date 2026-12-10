
using MySqlConnector;
using MinorProject5.Data.Database;
using MinorProject5.Data.Models;

namespace MinorProject5.Data.Repositories;

public class SettingRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public SettingRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<Setting>> GetAllAsync()
    {
        var settings = new List<Setting>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT SettingId, SettingKey, SettingValue
            FROM Settings
            ORDER BY SettingId
            """;

        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            settings.Add(new Setting
            {
                SettingId = reader.GetInt32("SettingId"),
                SettingKey = reader.GetString("SettingKey"),
                SettingValue = reader.GetString("SettingValue")
            });
        }

        return settings;
    }

    public async Task<Setting?> GetByIdAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT SettingId, SettingKey, SettingValue
            FROM Settings
            WHERE SettingId = @Id
            """;

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Setting
            {
                SettingId = reader.GetInt32("SettingId"),
                SettingKey = reader.GetString("SettingKey"),
                SettingValue = reader.GetString("SettingValue")
            };
        }

        return null;
    }
}
