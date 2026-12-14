using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public class AuthRepository
    {
        private const int Iterations = 600_000;

        private static byte[] HashPassword(
            string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                32);
        }

        public bool HasUsers()
        {
            using var connection =
                DatabaseConnection.GetConnection();

            connection.Open();

            string query = @"SELECT CASE
                WHEN EXISTS (SELECT 1 FROM dbo.Users)
                THEN 1 ELSE 0 END";

            using var command =
                new SqlCommand(query, connection);

            return (int)command.ExecuteScalar()! == 1;
        }

        public bool CreateInitialUser(
            string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                username.Length > 50 ||
                password.Length < 12 ||
                password.Length > 128)
            {
                return false;
            }

            byte[] salt =
                RandomNumberGenerator.GetBytes(16);

            byte[] hash = HashPassword(password, salt);

            using var connection =
                DatabaseConnection.GetConnection();

            connection.Open();

            string query = @"
                INSERT INTO dbo.Users
                    (Username, Salt, Hash)
                SELECT @Username, @Salt, @Hash
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM dbo.Users
                    WITH (UPDLOCK, HOLDLOCK)
                )";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Username", SqlDbType.NVarChar, 50)
                .Value = username;

            command.Parameters.Add(
                "@Salt", SqlDbType.VarBinary, 16)
                .Value = salt;

            command.Parameters.Add(
                "@Hash", SqlDbType.VarBinary, 32)
                .Value = hash;

            return command.ExecuteNonQuery() > 0;
        }

        public bool Login(
            string username, string password)
        {
            if (username.Length > 50 ||
                password.Length > 128)
                return false;

            using var connection =
                DatabaseConnection.GetConnection();

            connection.Open();

            string query = @"SELECT Salt, Hash
                FROM dbo.Users
                WHERE Username = @Username";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@Username", SqlDbType.NVarChar, 50)
                .Value = username;

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                HashPassword(password, new byte[16]);
                return false;
            }

            byte[] salt = (byte[])reader["Salt"];
            byte[] storedHash = (byte[])reader["Hash"];

            byte[] enteredHash =
                HashPassword(password, salt);

            return CryptographicOperations.FixedTimeEquals(
                storedHash, enteredHash);
        }
    }
}