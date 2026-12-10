
using MySqlConnector;
using MinorProject5.Data.Database;
using MinorProject5.Data.Models;

namespace MinorProject5.Data.Repositories;

public class WorkoutStatusRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public WorkoutStatusRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // GET ALL WORKOUT STATUSES
    public async Task<List<WorkoutStatus>> GetAllAsync()
    {
        var statuses = new List<WorkoutStatus>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT WorkoutStatusId, StatusName
            FROM WorkoutStatuses
            ORDER BY WorkoutStatusId
            """;

        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            statuses.Add(new WorkoutStatus
            {
                WorkoutStatusId = reader.GetInt32("WorkoutStatusId"),
                StatusName = reader.GetString("StatusName")
            });
        }

        return statuses;
    }

    // GET ONE WORKOUT STATUS
    public async Task<WorkoutStatus?> GetByIdAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT WorkoutStatusId, StatusName
            FROM WorkoutStatuses
            WHERE WorkoutStatusId = @Id
            """;

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new WorkoutStatus
            {
                WorkoutStatusId = reader.GetInt32("WorkoutStatusId"),
                StatusName = reader.GetString("StatusName")
            };
        }

        return null;
    }
}
