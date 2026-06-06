using MySql.Data.MySqlClient;
using System;
using System.Data.SqlClient;

namespace ResultManagementSystem
{
    class DatabaseHelper
    {
        private static string connectionString =
            "Server=localhost;Database=rms_alhadeed;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}