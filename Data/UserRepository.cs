using System;
using System.Collections.Generic;
using System.Data.SQLite;
using NurseGuideApp.Models;

namespace NurseGuideApp.Data
{
    /// <summary>
    /// Repository for user data access operations
    /// </summary>
    public class UserRepository : IUserRepository
    {
        /// <inheritdoc/>
        public User? GetByUsername(string username)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Users WHERE Username = @username COLLATE NOCASE";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);
            
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapUser(reader);
            }
            return null;
        }

        /// <inheritdoc/>
        public User? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Users WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapUser(reader);
            }
            return null;
        }

        /// <inheritdoc/>
        public int Add(User user)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Users (Username, PasswordHash, Role, IsActive, DisplayName) 
                          VALUES (@username, @passwordHash, @role, @isActive, @displayName);
                          SELECT last_insert_rowid();";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@role", (int)user.Role);
            cmd.Parameters.AddWithValue("@isActive", user.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@displayName", user.DisplayName);
            
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <inheritdoc/>
        public void Update(User user)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Users 
                          SET Username = @username, 
                              PasswordHash = @passwordHash, 
                              Role = @role, 
                              IsActive = @isActive,
                              DisplayName = @displayName
                          WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", user.Id);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@role", (int)user.Role);
            cmd.Parameters.AddWithValue("@isActive", user.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@displayName", user.DisplayName);
            
            cmd.ExecuteNonQuery();
        }

        /// <inheritdoc/>
        public List<User> GetAll()
        {
            var users = new List<User>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Users";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            
            while (reader.Read())
            {
                users.Add(MapUser(reader));
            }
            return users;
        }

        /// <summary>
        /// Maps a SQLiteDataReader to a User object
        /// </summary>
        private User MapUser(SQLiteDataReader reader)
        {
            return new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                Username = reader["Username"].ToString() ?? "",
                PasswordHash = reader["PasswordHash"].ToString() ?? "",
                Role = (UserRole)Convert.ToInt32(reader["Role"]),
                IsActive = Convert.ToInt32(reader["IsActive"]) == 1,
                DisplayName = reader["DisplayName"].ToString() ?? ""
            };
        }
    }
}
