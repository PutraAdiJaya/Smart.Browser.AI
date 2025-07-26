using SmartBrowserAI.Models;
using System.Windows.Media;

namespace SmartBrowserAI.Helpers
{
    /// <summary>
    /// Helper class for category-related operations
    /// </summary>
    public static class CategoryHelper
    {
        /// <summary>
        /// Get display name for category
        /// </summary>
        public static string GetCategoryDisplayName(EngineCategory category)
        {
            return category switch
            {
                EngineCategory.ConversationalAI => "Conversational AI",
                EngineCategory.PrivacySearch => "Privacy Search",
                EngineCategory.AIArtGeneration => "AI Art Generation",
                EngineCategory.TranslationWriting => "Translation & Writing",
                EngineCategory.DesignCreativity => "Design & Creativity",

                EngineCategory.ResearchLearning => "Research & Learning",
                EngineCategory.VideoEditing => "Video Editing",
                EngineCategory.VoiceGeneration => "Voice Generation",

                EngineCategory.MusicGeneration => "Music Generation",
                EngineCategory.OpenSourceAI => "Open-source AI",

                EngineCategory.BackgroundRemoval => "Background Removal",
                EngineCategory.ParaphrasingWriting => "Paraphrasing & Writing",
                EngineCategory.WritingEnhancement => "Writing Enhancement",

                EngineCategory.AIAPIs => "AI APIs",
                // INTERACTIVE CATEGORIES - Optimized for All-in-One Browser
                EngineCategory.PenetrationTesting => "Penetration Testing",
                EngineCategory.OSINTTools => "OSINT Tools",
                EngineCategory.APITesting => "API Testing",
                EngineCategory.ProductivityTools => "Productivity Tools",
                EngineCategory.DesignResources => "Design Resources",
                EngineCategory.ResearchTools => "Research Tools",
                EngineCategory.SecurityTools => "Security Tools",
                _ => category.ToString()
            };
        }

        /// <summary>
        /// Get color for category pill
        /// </summary>
        public static SolidColorBrush GetCategoryColor(EngineCategory category)
        {
            return category switch
            {
                EngineCategory.ConversationalAI => new SolidColorBrush(Color.FromRgb(59, 130, 246)), // Blue
                EngineCategory.PrivacySearch => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green
                EngineCategory.AIArtGeneration => new SolidColorBrush(Color.FromRgb(147, 51, 234)), // Purple
                EngineCategory.TranslationWriting => new SolidColorBrush(Color.FromRgb(249, 115, 22)), // Orange
                EngineCategory.DesignCreativity => new SolidColorBrush(Color.FromRgb(236, 72, 153)), // Pink

                EngineCategory.ResearchLearning => new SolidColorBrush(Color.FromRgb(99, 102, 241)), // Indigo
                EngineCategory.VideoEditing => new SolidColorBrush(Color.FromRgb(239, 68, 68)), // Red
                EngineCategory.VoiceGeneration => new SolidColorBrush(Color.FromRgb(168, 85, 247)), // Violet

                EngineCategory.MusicGeneration => new SolidColorBrush(Color.FromRgb(217, 70, 239)), // Fuchsia
                EngineCategory.OpenSourceAI => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Emerald

                EngineCategory.BackgroundRemoval => new SolidColorBrush(Color.FromRgb(156, 163, 175)), // Gray
                EngineCategory.ParaphrasingWriting => new SolidColorBrush(Color.FromRgb(251, 191, 36)), // Yellow
                EngineCategory.WritingEnhancement => new SolidColorBrush(Color.FromRgb(34, 197, 94)), // Green

                EngineCategory.AIAPIs => new SolidColorBrush(Color.FromRgb(100, 116, 139)), // Slate
                // INTERACTIVE CATEGORIES - Optimized Colors
                EngineCategory.PenetrationTesting => new SolidColorBrush(Color.FromRgb(220, 38, 38)), // Dark Red
                EngineCategory.OSINTTools => new SolidColorBrush(Color.FromRgb(79, 70, 229)), // Deep Blue
                EngineCategory.APITesting => new SolidColorBrush(Color.FromRgb(245, 101, 101)), // Light Red
                EngineCategory.ProductivityTools => new SolidColorBrush(Color.FromRgb(20, 184, 166)), // Teal
                EngineCategory.DesignResources => new SolidColorBrush(Color.FromRgb(168, 85, 247)), // Violet
                EngineCategory.ResearchTools => new SolidColorBrush(Color.FromRgb(99, 102, 241)), // Indigo
                EngineCategory.SecurityTools => new SolidColorBrush(Color.FromRgb(185, 28, 28)), // Red
                _ => new SolidColorBrush(Color.FromRgb(107, 114, 128)) // Default gray
            };
        }

        /// <summary>
        /// Get all available categories
        /// </summary>
        public static List<EngineCategory> GetAllCategories()
        {
            return Enum.GetValues<EngineCategory>().ToList();
        }
    }
}
