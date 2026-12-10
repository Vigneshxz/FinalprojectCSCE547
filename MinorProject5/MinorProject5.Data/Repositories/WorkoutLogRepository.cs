
using MySqlConnector;
using MinorProject5.Data.Database;
using MinorProject5.Data.Models;

namespace MinorProject5.Data.Repositories;

public class WorkoutLogRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public WorkoutLogRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // GET ALL WORKOUT LOGS
    public async Task<List<WorkoutLog>> GetAllAsync()
    {
        var logs = new List<WorkoutLog>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT WorkoutLogId, ClientId, ExerciseId, WorkoutStatusId,
                   WorkoutDate, Sets, Reps, WeightKg, Notes
            FROM WorkoutLogs
            ORDER BY WorkoutDate DESC, WorkoutLogId DESC
            """;

        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            logs.Add(MapWorkoutLog(reader));
        }

        return logs;
    }

    // GET ONE WORKOUT LOG
    public async Task<WorkoutLog?> GetByIdAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT WorkoutLogId, ClientId, ExerciseId, WorkoutStatusId,
                   WorkoutDate, Sets, Reps, WeightKg, Notes
            FROM WorkoutLogs
            WHERE WorkoutLogId = @Id
            """;

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return MapWorkoutLog(reader);
        }

        return null;
    }

    // ADD WORKOUT LOG
    public async Task<int> InsertAsync(WorkoutLog log)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO WorkoutLogs
                (ClientId, ExerciseId, WorkoutStatusId, WorkoutDate,
                 Sets, Reps, WeightKg, Notes)
            VALUES
                (@ClientId, @ExerciseId, @WorkoutStatusId, @WorkoutDate,
                 @Sets, @Reps, @WeightKg, @Notes);

            SELECT LAST_INSERT_ID();
            """;

        await using var command = new MySqlCommand(sql, connection);
        AddParameters(command, log);

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    // UPDATE WORKOUT LOG
    public async Task<bool> UpdateAsync(WorkoutLog log)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            UPDATE WorkoutLogs
            SET ClientId = @ClientId,
                ExerciseId = @ExerciseId,
                WorkoutStatusId = @WorkoutStatusId,
                WorkoutDate = @WorkoutDate,
                Sets = @Sets,
                Reps = @Reps,
                WeightKg = @WeightKg,
                Notes = @Notes
            WHERE WorkoutLogId = @WorkoutLogId
            """;

        await using var command = new MySqlCommand(sql, connection);
        AddParameters(command, log);
        command.Parameters.AddWithValue("@WorkoutLogId", log.WorkoutLogId);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    // DELETE WORKOUT LOG
    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            DELETE FROM WorkoutLogs
            WHERE WorkoutLogId = @Id
            """;

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParameters(MySqlCommand command, WorkoutLog log)
    {
        command.Parameters.AddWithValue("@ClientId", log.ClientId);
        command.Parameters.AddWithValue("@ExerciseId", log.ExerciseId);
        command.Parameters.AddWithValue("@WorkoutStatusId", log.WorkoutStatusId);
        command.Parameters.AddWithValue("@WorkoutDate", log.WorkoutDate.Date);
        command.Parameters.AddWithValue("@Sets", log.Sets);
        command.Parameters.AddWithValue("@Reps", log.Reps);
        command.Parameters.AddWithValue("@WeightKg", log.WeightKg);
        command.Parameters.AddWithValue("@Notes", (object?)log.Notes ?? DBNull.Value);
    }

    private static WorkoutLog MapWorkoutLog(MySqlDataReader reader)
    {
        return new WorkoutLog
        {
            WorkoutLogId = reader.GetInt32("WorkoutLogId"),
            ClientId = reader.GetInt32("ClientId"),
            ExerciseId = reader.GetInt32("ExerciseId"),
            WorkoutStatusId = reader.GetInt32("WorkoutStatusId"),
            WorkoutDate = reader.GetDateTime("WorkoutDate"),
            Sets = reader.GetInt32("Sets"),
            Reps = reader.GetInt32("Reps"),
            WeightKg = reader.GetDecimal("WeightKg"),
            Notes = reader.IsDBNull(reader.GetOrdinal("Notes"))
                ? null
                : reader.GetString("Notes")
        };
    }
}

