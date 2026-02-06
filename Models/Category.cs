namespace NurseGuideApp.Models
{
    /// <summary>
    /// Represents a FAQ category
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Unique identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Category name (e.g., "منشی", "ماما/پرستار")
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional description
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Display order
        /// </summary>
        public int DisplayOrder { get; set; }
    }
}
