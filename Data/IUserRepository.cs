using NurseGuideApp.Models;

namespace NurseGuideApp.Data
{
    /// <summary>
    /// Interface for user data access operations
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Gets a user by username
        /// </summary>
        /// <param name="username">Username to search for</param>
        /// <returns>User if found, null otherwise</returns>
        User? GetByUsername(string username);

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User if found, null otherwise</returns>
        User? GetById(int id);

        /// <summary>
        /// Adds a new user
        /// </summary>
        /// <param name="user">User to add</param>
        /// <returns>ID of the newly created user</returns>
        int Add(User user);

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="user">User to update</param>
        void Update(User user);

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>List of all users</returns>
        List<User> GetAll();
    }
}
