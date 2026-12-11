using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace QUIZLIVE.server.Database
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString = @"Server=laptop-x\SQL2025LAB;    
              Database=QuizLiveDB_New;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True;";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
