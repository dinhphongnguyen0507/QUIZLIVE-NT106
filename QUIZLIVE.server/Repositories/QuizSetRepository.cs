
using Microsoft.Data.SqlClient;
using System.Data;
using QUIZLIVE.server.Database;
using QUIZLIVE.shared.Messages;
using System.Collections.Generic;
namespace QUIZLIVE.server.Repositories
{
    public class QuizSetRepository
    {
        public int CreateQuizSet(
            int hostId,
            string title,
            string? description)
        {
            string sql = @"
                INSERT INTO dbo.QuizSets
                (
                    HostId,
                    Title,
                    Description
                )
                VALUES
                (
                    @HostId,
                    @Title,
                    @Description
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            using SqlCommand command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@HostId",
                SqlDbType.Int
            ).Value = hostId;

            command.Parameters.Add(
                "@Title",
                SqlDbType.NVarChar,
                100
            ).Value = title;

            command.Parameters.Add(
                "@Description",
                SqlDbType.NVarChar,
                500
            ).Value = string.IsNullOrWhiteSpace(description)
                ? DBNull.Value
                : description;

            connection.Open();

            int quizSetId = Convert.ToInt32(
                command.ExecuteScalar()
            );

            return quizSetId;
        }
        public List<QuizSetSummary> GetQuizSetsByHost(int hostId)
        {
            string sql = @"
        SELECT
    QuizSetId,
    Title,
    Description,
    CreateAT AS CreatedAt
FROM dbo.QuizSets
        WHERE HostId = @HostId
        ORDER BY CreatedAt DESC;
    ";

            List<QuizSetSummary> danhSach = new();

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            using SqlCommand command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@HostId",
                SqlDbType.Int
            ).Value = hostId;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                danhSach.Add(new QuizSetSummary
                {
                    QuizSetId = reader.GetInt32(
                        reader.GetOrdinal("QuizSetId")
                    ),

                    Title = reader.GetString(
                        reader.GetOrdinal("Title")
                    ),

                    Description = reader.IsDBNull(
                        reader.GetOrdinal("Description")
                    )
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("Description")
                        ),

                    CreatedAt = reader.GetDateTime(
                        reader.GetOrdinal("CreatedAt")
                    )
                });
            }

            return danhSach;
        }
    }
}
