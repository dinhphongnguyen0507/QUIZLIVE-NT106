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

        public List<MatchHistoryItem> GetMatchHistoryByHost(int hostId)
        {
            string sql = @"
                SELECT
                    r.RoomId,
                    q.Title AS QuizTitle,
                    r.Pin,
                    COUNT(gr.ResultId) AS PlayerCount,
                    ISNULL(w.PlayerName, N'') AS WinnerName,
                    ISNULL(w.TotalScore, 0) AS TopScore,
                    MAX(gr.CompletedAt) AS CompletedAt
                FROM dbo.GameRooms r
                INNER JOIN dbo.QuizSets q ON r.QuizSetId = q.QuizSetId
                INNER JOIN dbo.GameResults gr ON gr.RoomId = r.RoomId
                OUTER APPLY
                (
                    SELECT TOP 1 PlayerName, TotalScore
                    FROM dbo.GameResults
                    WHERE RoomId = r.RoomId
                    ORDER BY Rank ASC, TotalScore DESC, ResultId ASC
                ) w
                WHERE q.HostId = @HostId
                GROUP BY r.RoomId, q.Title, r.Pin, w.PlayerName, w.TotalScore
                ORDER BY MAX(gr.CompletedAt) DESC, r.RoomId DESC;";

            List<MatchHistoryItem> danhSach = new();

            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.Add("@HostId", SqlDbType.Int).Value = hostId;

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            int ordRoomId = reader.GetOrdinal("RoomId");
            int ordTitle = reader.GetOrdinal("QuizTitle");
            int ordPin = reader.GetOrdinal("Pin");
            int ordCount = reader.GetOrdinal("PlayerCount");
            int ordWinner = reader.GetOrdinal("WinnerName");
            int ordTopScore = reader.GetOrdinal("TopScore");
            int ordCompletedAt = reader.GetOrdinal("CompletedAt");

            while (reader.Read())
            {
                danhSach.Add(new MatchHistoryItem
                {
                    RoomId = reader.GetInt32(ordRoomId),
                    QuizTitle = reader.GetString(ordTitle),
                    Pin = reader.GetString(ordPin).Trim(),
                    PlayerCount = reader.GetInt32(ordCount),
                    WinnerName = reader.GetString(ordWinner),
                    TopScore = reader.GetInt32(ordTopScore),
                    CompletedAt = reader.GetDateTime(ordCompletedAt)
                });
            }

            return danhSach;
        }

        public (string QuizTitle, string Pin, List<PlayerResult> Results)? GetMatchResultsForHost(int roomId, int hostId)
        {
            using SqlConnection connection = DatabaseConnection.GetConnection();
            connection.Open();

            string metaSql = @"
                SELECT q.Title, r.Pin
                FROM dbo.GameRooms r
                INNER JOIN dbo.QuizSets q ON r.QuizSetId = q.QuizSetId
                WHERE r.RoomId = @RoomId
                  AND q.HostId = @HostId;";

            string quizTitle;
            string pin;

            using (SqlCommand metaCmd = new SqlCommand(metaSql, connection))
            {
                metaCmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;
                metaCmd.Parameters.Add("@HostId", SqlDbType.Int).Value = hostId;

                using SqlDataReader metaReader = metaCmd.ExecuteReader();
                if (!metaReader.Read())
                    return null;

                quizTitle = metaReader.GetString(metaReader.GetOrdinal("Title"));
                pin = metaReader.GetString(metaReader.GetOrdinal("Pin")).Trim();
            }

            string resultsSql = @"
                SELECT PlayerName, TotalScore, Rank
                FROM dbo.GameResults
                WHERE RoomId = @RoomId
                ORDER BY Rank ASC, TotalScore DESC, ResultId ASC;";

            List<PlayerResult> results = new();
            using (SqlCommand resultsCmd = new SqlCommand(resultsSql, connection))
            {
                resultsCmd.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;

                using SqlDataReader reader = resultsCmd.ExecuteReader();
                int ordName = reader.GetOrdinal("PlayerName");
                int ordScore = reader.GetOrdinal("TotalScore");
                int ordRank = reader.GetOrdinal("Rank");

                while (reader.Read())
                {
                    results.Add(new PlayerResult
                    {
                        PlayerName = reader.GetString(ordName),
                        TotalScore = reader.GetInt32(ordScore),
                        Rank = reader.GetInt32(ordRank)
                    });
                }
            }

            return (quizTitle, pin, results);
        }
    }
}
