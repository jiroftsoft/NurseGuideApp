using NurseGuideApp.Models;

namespace NurseGuideApp.Services
{
    /// <summary>
    /// Singleton session manager for storing current user
    /// </summary>
    public class SessionManager : ISessionManager
    {
        private static SessionManager? _instance;
        private static readonly object _lock = new object();
        private User? _currentUser;

        private SessionManager() { }

        /// <summary>
        /// Gets the singleton instance
        /// </summary>
        public static SessionManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new SessionManager();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <inheritdoc/>
        public User? CurrentUser => _currentUser;

        /// <inheritdoc/>
        public bool IsAdmin => _currentUser?.Role == UserRole.Admin;

        /// <inheritdoc/>
        public bool IsAuthenticated => _currentUser != null;

        /// <inheritdoc/>
        public void SetCurrentUser(User? user)
        {
            _currentUser = user;
        }

        /// <inheritdoc/>
        public void ClearSession()
        {
            _currentUser = null;
        }
    }
}
