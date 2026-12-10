
using MySqlConnector;
using MinorProject5.Data.Database;
using MinorProject5.Data.Models;

namespace MinorProject5.Data.Repositories;

public class TrainingPlanRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public TrainingPlanRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<TrainingPlan>> GetAllAsync()
    {
        var plans = new List<TrainingPlan>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT TrainingPlanId, PlanName, ClientId, TrainerId,
                   StartDate, DurationWeeks
            FROM TrainingPlans
            ORDER BY TrainingPlanId
            """;

        await using var command = new MySqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            plans.Add(MapTrainingPlan(reader));
        }

        return plans;
    }

    public async Task<TrainingPlan?> GetByIdAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT TrainingPlanId, PlanName, ClientId, TrainerId,
                   StartDate, DurationWeeks
            FROM TrainingPlans
            WHERE TrainingPlanId = @Id
            """;

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapTrainingPlan(reader) : null;
    }

    public async Task<int> InsertAsync(TrainingPlan plan)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO TrainingPlans
                (PlanName, ClientId, TrainerId, StartDate, DurationWeeks)
            VALUES
                (@PlanName, @ClientId, @TrainerId, @StartDate, @DurationWeeks)
            """;

        await using var command = new MySqlCommand(sql, connection);
        AddParameters(command, plan);

        await command.ExecuteNonQueryAsync();

        return checked((int)command.LastInsertedId);
    }

    public async Task<bool> UpdateAsync(TrainingPlan plan)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            UPDATE TrainingPlans
            SET PlanName = @PlanName,
                ClientId = @ClientId,
                TrainerId = @TrainerId,
                StartDate = @StartDate,
                DurationWeeks = @DurationWeeks
            WHERE TrainingPlanId = @TrainingPlanId
            """;

        await using var command = new MySqlCommand(sql, connection);
        AddParameters(command, plan);
        command.Parameters.AddWithValue("@TrainingPlanId", plan.TrainingPlanId);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql =
            "DELETE FROM TrainingPlans WHERE TrainingPlanId = @Id";

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static void AddParameters(MySqlCommand command, TrainingPlan plan)
    {
        command.Parameters.AddWithValue("@PlanName", plan.PlanName);
        command.Parameters.AddWithValue("@ClientId", plan.ClientId);
        command.Parameters.AddWithValue("@TrainerId", plan.TrainerId);
        command.Parameters.AddWithValue("@StartDate", plan.StartDate.Date);
        command.Parameters.AddWithValue("@DurationWeeks", plan.DurationWeeks);
    }

    private static TrainingPlan MapTrainingPlan(MySqlDataReader reader)
    {
        return new TrainingPlan
        {
            TrainingPlanId = reader.GetInt32("TrainingPlanId"),
            PlanName = reader.GetString("PlanName"),
            ClientId = reader.GetInt32("ClientId"),
            TrainerId = reader.GetInt32("TrainerId"),
            StartDate = reader.GetDateTime("StartDate"),
            DurationWeeks = reader.GetInt32("DurationWeeks")
        };
    }
}
