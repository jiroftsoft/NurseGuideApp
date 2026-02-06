using NurseGuideApp.Models;

namespace NurseGuideApp.Services
{
    /// <summary>
    /// Interface for managing user session
    /// </summary>
    public interface ISessionManager
    {
        /// <summary>
        /// Gets the currently logged-in user
        /// </summary>
        User? CurrentUser { get; }

        /// <summary>
        /// Sets the current user session
        /// </summary>
        /// <param name="user">User to set as current</param>
        void SetCurrentUser(User? user);

        /// <summary>
        /// Clears the current user session (logout)
        /// </summary>
        void ClearSession();

        /// <summary>
        /// Checks if current user has admin role
        /// </summary>
        bool IsAdmin { get; }

        /// <summary>
        /// Checks if a user is currently logged in
        /// </summary>
        bool IsAuthenticated { get; }
    }
}
