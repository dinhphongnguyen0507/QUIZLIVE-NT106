
using Microsoft.Data.SqlClient;
using System.Data;
using QUIZLIVE.server.Database;
using QUIZLIVE.shared.Messages;
using System.Collections.Generic;
using QUIZLIVE.shared.BoCauHoi;
namespace QUIZLIVE.server.Repositories
{
    public class QuizSetRepository
    {
        public int CreateQuizSet( int hostId, string title, string? description)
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

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@HostId", SqlDbType.Int).Value = hostId;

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

            int quizSetId = Convert.ToInt32(command.ExecuteScalar());

            return quizSetId;
        }
        public List<QuizSetSummary> GetQuizSetsByHost(int hostId)
        {
            string sql = @"
        SELECT
        QuizSetId,
        Title,
        Description,
         CreatedAt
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

        public void AddChiTietCauHoi(int quizId, List<ChiTietCauHoi> listcauHoi)
        { 
            using SqlConnection connect = DatabaseConnection.GetConnection();
            connect.Open();
            using SqlTransaction transac = connect.BeginTransaction();

            try
            {
                using (SqlCommand XoaCmd = new SqlCommand( "DELETE FROM dbo.Question WHERE QuizSetId = @QuizSetId;", connect, transac))
                {
                    XoaCmd.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizId;
                    XoaCmd.ExecuteNonQuery();
                }
                string cmd = @"INSERT INTO dbo.Question ( QuizSetID, TenCauHoi , optionA , optionB , optionC , optionD , DapAn ) VALUES ( @QuizSetID , @TenCauHoi , @optionA , @optionB , @optionC , @optionD , @DapAn)";
                foreach (var ques in listcauHoi)
                {
                    using SqlCommand command = new SqlCommand(cmd, connect, transac);
                    command.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizId;
                    command.Parameters.Add("@TenCauHoi", SqlDbType.NVarChar, 500).Value = ques.CauHoi;
                    command.Parameters.Add("@optionA", SqlDbType.NVarChar, 200).Value = ques.OptionA;
                    command.Parameters.Add("@optionB", SqlDbType.NVarChar, 200).Value = ques.OptionB;
                    command.Parameters.Add("@optionC", SqlDbType.NVarChar, 200).Value = ques.OptionC;
                    command.Parameters.Add("@optionD", SqlDbType.NVarChar, 200).Value = ques.OptionD;
                    command.Parameters.Add("DapAn", SqlDbType.NVarChar,200).Value = ques.DapAn;

                    command.ExecuteNonQuery();

                }
                transac.Commit();
            }
            catch
            {
                transac.Rollback();
                throw;
            }
        }

        public List<ChiTietCauHoi> LayChiTietCauHoi ( int quizID)
        {
            string cmd = @"SELECT TenCauHoi, optionA, optionB, optionC, optionD, DapAn FROM dbo.Question WHERE QuizSetID = @quizID ORDER BY QuestionID ASC;";

            List<ChiTietCauHoi> chitietCauHoi = new();
            using SqlConnection connect = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(cmd, connect);
            command.Parameters.Add("@quizID", SqlDbType.Int).Value = quizID;
            connect.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                chitietCauHoi.Add(new ChiTietCauHoi
                {
                    CauHoi = reader.GetString(reader.GetOrdinal("TenCauHoi")),
                    OptionA = reader.GetString(reader.GetOrdinal("optionA")),
                    OptionB = reader.GetString(reader.GetOrdinal("optionB")),
                    OptionC = reader.GetString(reader.GetOrdinal("optionC")),
                    OptionD = reader.GetString(reader.GetOrdinal("optionD")),
                    DapAn = reader.GetString(reader.GetOrdinal("DapAn")),

                });
            }
            return chitietCauHoi;

        }

        public int GetQuestionCount(int quizSetId)
        {
            const string sql = @"SELECT COUNT(*) FROM dbo.Question WHERE QuizSetId = @QuizSetId;";

            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizSetId;

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar());
        }

        public List<QuestionMessage> GetQuestionsForRoom(
            int quizSetId,
            int roomId,
            int defaultTimeLimitSeconds)
        {
            string sql = @"
                SELECT
                    QuestionId,
                    TenCauHoi,
                    optionA,
                    optionB,
                    optionC,
                    optionD
                FROM dbo.Question
                WHERE QuizSetId = @QuizSetId
                ORDER BY QuestionId ASC;";

            List<QuestionMessage> danhSach = new();

            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizSetId;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                danhSach.Add(new QuestionMessage
                {
                    RoomId = roomId,
                    QuestionId = reader.GetInt32(reader.GetOrdinal("QuestionId")),
                    QuestionText = reader.GetString(reader.GetOrdinal("TenCauHoi")),
                    OptionA = reader.GetString(reader.GetOrdinal("optionA")),
                    OptionB = reader.GetString(reader.GetOrdinal("optionB")),
                    OptionC = reader.GetString(reader.GetOrdinal("optionC")),
                    OptionD = reader.GetString(reader.GetOrdinal("optionD")),
                    TimeLimitSeconds = defaultTimeLimitSeconds
                });
            }

            for (int i = 0; i < danhSach.Count; i++)
            {
                danhSach[i].QuestionIndex = i + 1;
                danhSach[i].TotalQuestions = danhSach.Count;
            }

            return danhSach;
        }
        public Dictionary<int, string> GetCorrectOptionsForQuizSet(int quizSetId)
        {
            string sql = @"
        SELECT
            QuestionId,
            DapAn,
            optionA,
            optionB,
            optionC,
            optionD
        FROM dbo.Question
        WHERE QuizSetId = @QuizSetId";

            Dictionary<int, string> dapAnDung = new();

            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizSetId;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int questionId = reader.GetInt32(
                    reader.GetOrdinal("QuestionId"));

                string dapAn = reader.GetString(
                    reader.GetOrdinal("DapAn")).Trim();

                string[] cacLuaChon =
                {
            reader.GetString(reader.GetOrdinal("optionA")).Trim(),
            reader.GetString(reader.GetOrdinal("optionB")).Trim(),
            reader.GetString(reader.GetOrdinal("optionC")).Trim(),
            reader.GetString(reader.GetOrdinal("optionD")).Trim()
        };

                string[] kyHieu = { "A", "B", "C", "D" };
                string dapAnDungCuaCau = "";

                for (int i = 0; i < 4; i++)
                {
                   
                    if (dapAn.Equals(
                            kyHieu[i],
                            StringComparison.OrdinalIgnoreCase)
                        || dapAn.Equals(
                            cacLuaChon[i],
                            StringComparison.OrdinalIgnoreCase))
                    {
                        dapAnDungCuaCau = kyHieu[i];
                        break;
                    }
                }

                if (dapAnDungCuaCau == "")
                {
                    throw new InvalidOperationException(
                        $"Đáp án đúng của câu hỏi {questionId} không khớp với A, B, C hoặc D.");
                }

                dapAnDung.Add(questionId, dapAnDungCuaCau);
            }
            return dapAnDung;
        }
    }
}
