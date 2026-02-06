using NurseGuideApp.Models;

namespace NurseGuideApp.Data
{
    /// <summary>
    /// Interface for category data access operations
    /// </summary>
    public interface ICategoryRepository
    {
        /// <summary>
        /// Gets all categories ordered by DisplayOrder
        /// </summary>
        List<Category> GetAll();

        /// <summary>
        /// Gets a category by ID
        /// </summary>
        Category? GetById(int id);

        /// <summary>
        /// Gets a category by name
        /// </summary>
        Category? GetByName(string name);

        /// <summary>
        /// Adds a new category
        /// </summary>
        int Add(Category category);

        /// <summary>
        /// Updates an existing category
        /// </summary>
        void Update(Category category);

        /// <summary>
        /// Deletes a category
        /// </summary>
        void Delete(int id);

        /// <summary>
        /// Checks if category name already exists
        /// </summary>
        bool NameExists(string name, int? excludeId = null);
    }
}
