using System.Data;
using Microsoft.Data.SqlClient;
using QUIZLIVE.server.Database;
using QUIZLIVE.server.Models;
namespace QUIZLIVE.server.Repositories
{
    public class HostRepository
    {
        public bool UsernameExists(string username)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.Hosts
                WHERE Username = @Username";

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            using SqlCommand command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@Username",
                SqlDbType.VarChar,
                50
            ).Value = username;

            connection.Open();

            int count = Convert.ToInt32(command.ExecuteScalar());

            return count > 0;
        }
        public bool RegisterHost(HostAccount host)
        {
            string sql = @"
        INSERT INTO dbo.Hosts
        (
            Username,
            PasswordHash,
            PasswordSalt,
            FullName
        )
        VALUES
        (
            @Username,
            @PasswordHash,
            @PasswordSalt,
            @FullName
        )";

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            using SqlCommand command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@Username", System.Data.SqlDbType.VarChar, 50
            ).Value = host.Username;

            command.Parameters.Add(
                "@PasswordHash", System.Data.SqlDbType.VarChar, 64
            ).Value = host.PasswordHash;

            command.Parameters.Add(
                "@PasswordSalt", System.Data.SqlDbType.VarChar, 64
            ).Value = host.PasswordSalt;

            command.Parameters.Add(
                "@FullName", System.Data.SqlDbType.NVarChar, 100
            ).Value = host.FullName;

            connection.Open();

            int result = command.ExecuteNonQuery();

            return result == 1;
        }
        public HostAccount? GetHostByUsername(string username)
        {
            string sql = @"
        SELECT
            HostId,
            Username,
            FullName,
            PasswordHash,
            PasswordSalt
        FROM dbo.Hosts
        WHERE Username = @Username";

            using SqlConnection connection =
                DatabaseConnection.GetConnection();

            using SqlCommand command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@Username",
                SqlDbType.VarChar,
                50
            ).Value = username;

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            HostAccount host = new HostAccount
            {
                HostId = reader.GetInt32(0),
                Username = reader.GetString(1),
                FullName = reader.GetString(2),
                PasswordHash = reader.GetString(3),
                PasswordSalt = reader.GetString(4)
            };

            return host;
        }
    }
}