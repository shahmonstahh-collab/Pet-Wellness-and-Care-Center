using System;
using System.Data;
using System.Data.SqlClient;
using PetCare.Data;

namespace PetCare.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
    }

    public static class Session
    {
        public static User Current { get; set; }
    }

    public static class Auth
    {
        public static bool Login(string username, string password)
        {
            Session.Current = null;
            DataTable users = Db.Query(
                "SELECT UserId, FullName, Username, Role FROM Users WHERE Username=@u AND PasswordHash=@p AND IsActive=1",
                new SqlParameter("@u", username),
                new SqlParameter("@p", Db.Hash(password)));
            if (users.Rows.Count == 0)
            {
                return false;
            }
            DataRow row = users.Rows[0];
            Session.Current = new User
            {
                Id = Convert.ToInt32(row["UserId"]),
                FullName = row["FullName"].ToString(),
                Username = row["Username"].ToString(),
                Role = row["Role"].ToString()
            };
            return true;
        }
    }
}
