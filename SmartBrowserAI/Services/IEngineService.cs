using SmartBrowserAI.Models;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Service interface for managing AI engines
    /// </summary>
    public interface IEngineService
    {
        /// <summary>
        /// Get all available AI engines
        /// </summary>
        /// <returns>List of AI engines</returns>
        Task<List<AIEngine>> GetEnginesAsync();

        /// <summary>
        /// Get engine by ID
        /// </summary>
        /// <param name="id">Engine ID</param>
        /// <returns>AI engine or null if not found</returns>
        Task<AIEngine?> GetEngineByIdAsync(string id);

        /// <summary>
        /// Test if an engine is accessible
        /// </summary>
        /// <param name="engine">Engine to test</param>
        /// <returns>True if accessible, false otherwise</returns>
        Task<bool> TestEngineAccessibilityAsync(AIEngine engine);

        /// <summary>
        /// Get engines by category
        /// </summary>
        /// <param name="category">Engine category</param>
        /// <returns>List of engines in the category</returns>
        Task<List<AIEngine>> GetEnginesByCategoryAsync(EngineCategory category);

        /// <summary>
        /// Search engines by name or description
        /// </summary>
        /// <param name="query">Search query</param>
        /// <returns>List of matching engines</returns>
        Task<List<AIEngine>> SearchEnginesAsync(string query);
    }
}
