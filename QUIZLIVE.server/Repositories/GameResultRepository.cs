using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QUIZLIVE.server.Database;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.server.Repositories
{
    public class GameResultRepository
    {
        public bool SaveGameResults(int roomId, List<PlayerResult> results)
        {
            if (results == null || results.Count == 0)
                return false;

            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string checkSql = @"
                    SELECT COUNT(1)
                    FROM dbo.GameResults
                    WHERE RoomId = @RoomId";

                using (SqlCommand checkCmd = new SqlCommand(checkSql, connection, transaction))
                {
                    checkCmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                    int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (existingCount > 0)
                    {
                        transaction.Commit();
                        return false;
                    }
                }

                string insertSql = @"
                    INSERT INTO dbo.GameResults
                    (
                        RoomId,
                        PlayerName,
                        TotalScore,
                        Rank,
                        CompletedAt
                    )
                    VALUES
                    (
                        @RoomId,
                        @PlayerName,
                        @TotalScore,
                        @Rank,
                        @CompletedAt
                    );";

                DateTime completedAt = DateTime.Now;

                foreach (PlayerResult item in results)
                {
                    using SqlCommand insertCmd = new SqlCommand(insertSql, connection, transaction);
                    insertCmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                    insertCmd.Parameters.Add("@PlayerName", SqlDbType.NVarChar, 100).Value = item.PlayerName;
                    insertCmd.Parameters.Add("@TotalScore", SqlDbType.Int).Value = item.TotalScore;
                    insertCmd.Parameters.Add("@Rank", SqlDbType.Int).Value = item.Rank;
                    insertCmd.Parameters.Add("@CompletedAt", SqlDbType.DateTime2).Value = completedAt;

                    insertCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
