namespace NurseGuideApp.Models
{
    /// <summary>
    /// Defines user roles in the system
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Regular user with read-only access
        /// </summary>
        User = 0,

        /// <summary>
        /// Administrator with full access (CRUD operations)
        /// </summary>
        Admin = 1
    }
}
