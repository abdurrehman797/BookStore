using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.Configuration;

namespace BookStore
{
    public static class Helper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(WebConfigurationManager.ConnectionStrings["BookStoreDB"].ConnectionString);
        }

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            byte[] hash = new Rfc2898DeriveBytes(password, salt, 10000).GetBytes(20);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string stored)
        {
            string[] parts = stored.Split(':');
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] hash = new Rfc2898DeriveBytes(password, salt, 10000).GetBytes(20);
            return Convert.ToBase64String(hash) == parts[1];
        }
    }
}