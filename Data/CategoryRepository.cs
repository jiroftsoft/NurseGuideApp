using System;
using System.Collections.Generic;
using System.Data.SQLite;
using NurseGuideApp.Models;

namespace NurseGuideApp.Data
{
    /// <summary>
    /// Repository for category data access operations
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
        public List<Category> GetAll()
        {
            var categories = new List<Category>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Categories ORDER BY DisplayOrder, Name";
            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            
            while (reader.Read())
            {
                categories.Add(MapCategory(reader));
            }
            return categories;
        }

        public Category? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Categories WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapCategory(reader);
            }
            return null;
        }

        public Category? GetByName(string name)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Categories WHERE Name = @name COLLATE NOCASE";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapCategory(reader);
            }
            return null;
        }

        public int Add(Category category)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Categories (Name, Description, DisplayOrder) 
                          VALUES (@name, @description, @displayOrder);
                          SELECT last_insert_rowid();";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", category.Name);
            cmd.Parameters.AddWithValue("@description", category.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@displayOrder", category.DisplayOrder);
            
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Category category)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Categories 
                          SET Name = @name, 
                              Description = @description, 
                              DisplayOrder = @displayOrder
                          WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", category.Id);
            cmd.Parameters.AddWithValue("@name", category.Name);
            cmd.Parameters.AddWithValue("@description", category.Description ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@displayOrder", category.DisplayOrder);
            
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "DELETE FROM Categories WHERE Id = @id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public bool NameExists(string name, int? excludeId = null)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "SELECT COUNT(*) FROM Categories WHERE Name = @name COLLATE NOCASE";
            if (excludeId.HasValue)
            {
                sql += " AND Id != @excludeId";
            }
            
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", name);
            if (excludeId.HasValue)
            {
                cmd.Parameters.AddWithValue("@excludeId", excludeId.Value);
            }
            
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        private Category MapCategory(SQLiteDataReader reader)
        {
            return new Category
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString() ?? "",
                Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                DisplayOrder = Convert.ToInt32(reader["DisplayOrder"])
            };
        }
    }
}
