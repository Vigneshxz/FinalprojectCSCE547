
using MySqlConnector;
using MinorProject5.Data.Database;
using MinorProject5.Data.Models;

namespace MinorProject5.Data.Repositories;

public class PlanExerciseRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public PlanExerciseRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // GET ALL EXERCISES FOR A TRAINING PLAN
    public async Task<List<PlanExercise>> GetByPlanIdAsync(int planId)
    {
        var exercises = new List<PlanExercise>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            SELECT pe.TrainingPlanId, pe.ExerciseId,
                   e.ExerciseName, pe.Sets, pe.Reps, pe.OrderNumber
            FROM PlanExercises pe
            INNER JOIN Exercises e ON pe.ExerciseId = e.ExerciseId
            WHERE pe.TrainingPlanId = @PlanId
            ORDER BY pe.OrderNumber
            """;

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PlanId", planId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            exercises.Add(new PlanExercise
            {
                TrainingPlanId = reader.GetInt32("TrainingPlanId"),
                ExerciseId = reader.GetInt32("ExerciseId"),
                ExerciseName = reader.GetString("ExerciseName"),
                Sets = reader.GetInt32("Sets"),
                Reps = reader.GetInt32("Reps"),
                OrderNumber = reader.GetInt32("OrderNumber")
            });
        }

        return exercises;
    }

    // ADD AN EXERCISE TO A TRAINING PLAN
    public async Task<bool> InsertAsync(PlanExercise planExercise)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO PlanExercises
                (TrainingPlanId, ExerciseId, Sets, Reps, OrderNumber)
            VALUES
                (@TrainingPlanId, @ExerciseId, @Sets, @Reps, @OrderNumber)
            """;

        await using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@TrainingPlanId", planExercise.TrainingPlanId);
        command.Parameters.AddWithValue("@ExerciseId", planExercise.ExerciseId);
        command.Parameters.AddWithValue("@Sets", planExercise.Sets);
        command.Parameters.AddWithValue("@Reps", planExercise.Reps);
        command.Parameters.AddWithValue("@OrderNumber", planExercise.OrderNumber);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    // UPDATE AN EXERCISE IN A TRAINING PLAN
    public async Task<bool> UpdateAsync(PlanExercise planExercise)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            UPDATE PlanExercises
            SET Sets = @Sets,
                Reps = @Reps,
                OrderNumber = @OrderNumber
            WHERE TrainingPlanId = @TrainingPlanId
              AND ExerciseId = @ExerciseId
            """;

        await using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@TrainingPlanId", planExercise.TrainingPlanId);
        command.Parameters.AddWithValue("@ExerciseId", planExercise.ExerciseId);
        command.Parameters.AddWithValue("@Sets", planExercise.Sets);
        command.Parameters.AddWithValue("@Reps", planExercise.Reps);
        command.Parameters.AddWithValue("@OrderNumber", planExercise.OrderNumber);

        return await command.ExecuteNonQueryAsync() > 0;
    }

    // REMOVE AN EXERCISE FROM A TRAINING PLAN
    public async Task<bool> DeleteAsync(int planId, int exerciseId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string sql = """
            DELETE FROM PlanExercises
            WHERE TrainingPlanId = @PlanId
              AND ExerciseId = @ExerciseId
            """;

        await using var command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@PlanId", planId);
        command.Parameters.AddWithValue("@ExerciseId", exerciseId);

        return await command.ExecuteNonQueryAsync() > 0;
    }
}
