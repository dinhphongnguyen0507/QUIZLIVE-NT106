using System.Data;
using Microsoft.Data.SqlClient;
using QUIZLIVE.server.Database;

namespace QUIZLIVE.server.Repositories
{
    public class GameRoomRepository
    {
        // Kiem tra bo cau hoi co ton tai va thuoc ve Host dang dang nhap khong
        public bool QuizSetBelongsToHost(int quizSetId, int hostId)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.QuizSets
                WHERE QuizSetId = @QuizSetId
                  AND HostId = @HostId";

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizSetId;
            command.Parameters.Add("@HostId", SqlDbType.Int).Value = hostId;

            connection.Open();

            int count = Convert.ToInt32(command.ExecuteScalar());

            return count > 0;
        }

        // Kiem tra PIN da duoc dung cho phong nao chua
        public bool PinExists(string pin)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.GameRooms
                WHERE Pin = @Pin";

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Pin", SqlDbType.Char, 6).Value = pin;

            connection.Open();

            int count = Convert.ToInt32(command.ExecuteScalar());

            return count > 0;
        }

        // Luu phong moi vao SQL Server, tra ve RoomId vua tao
        public int CreateRoom(int quizSetId, string pin)
        {
            string sql = @"
                INSERT INTO dbo.GameRooms
                (
                    QuizSetId,
                    Pin
                )
                VALUES
                (
                    @QuizSetId,
                    @Pin
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@QuizSetId", SqlDbType.Int).Value = quizSetId;
            command.Parameters.Add("@Pin", SqlDbType.Char, 6).Value = pin;

            connection.Open();

            int roomId = Convert.ToInt32(command.ExecuteScalar());

            return roomId;
        }
        public int? GetWaitingRoomIdByPin(string pin)
        {
            string sql = @"
        SELECT RoomId
        FROM dbo.GameRooms
        WHERE Pin = @Pin
        AND Status = 'Waiting'";

            using SqlConnection connection =  DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Pin", SqlDbType.Char, 6).Value = pin;

            connection.Open();

            object? ketQua = command.ExecuteScalar();

            if (ketQua == null || ketQua == DBNull.Value)
                return null;

            return Convert.ToInt32(ketQua);
        }
        public bool StartRoom(int roomId)
        {
            string sql = @"
        UPDATE dbo.GameRooms
        SET Status = 'Playing'
        WHERE RoomId = @RoomId
          AND Status = 'Waiting'";

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;

            connection.Open();

            int soDong = command.ExecuteNonQuery();

            return soDong > 0;
        }

        public int? GetQuizSetIdByRoomId(int roomId)
        {
            string sql = @"
                SELECT QuizSetId
                FROM dbo.GameRooms
                WHERE RoomId = @RoomId";

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;

            connection.Open();

            object? ketQua = command.ExecuteScalar();

            if (ketQua == null || ketQua == DBNull.Value)
                return null;

            return Convert.ToInt32(ketQua);
        }
        public bool FinishRoom(int roomId)
        {
            string sql = @"
        UPDATE dbo.GameRooms
        SET Status = 'Finished'
        WHERE RoomId = @RoomId
          AND Status = 'Playing'";

            using SqlConnection connection = DatabaseConnection.GetConnection();

            using SqlCommand command = new SqlCommand(sql, connection);

            command.Parameters.Add("@RoomId", SqlDbType.Int).Value = roomId;

            connection.Open();

            int soDong = command.ExecuteNonQuery();

            return soDong > 0;
        }
    }
}
