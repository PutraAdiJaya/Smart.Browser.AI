using SmartBrowserAI.Models;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Interface for predictive preloading based on user behavior patterns
    /// </summary>
    public interface IPredictivePreloader
    {
        /// <summary>
        /// Event fired when prediction model is updated
        /// </summary>
        event EventHandler<PredictionModelUpdatedEventArgs>? ModelUpdated;

        /// <summary>
        /// Event fired when engines are predicted for preloading
        /// </summary>
        event EventHandler<EnginesPredictedEventArgs>? EnginesPredicted;

        /// <summary>
        /// Initialize the predictive preloader
        /// </summary>
        Task InitializeAsync(PredictivePreloadingSettings settings);

        /// <summary>
        /// Record user interaction with an engine
        /// </summary>
        Task RecordInteractionAsync(AIEngine engine, UserInteractionType interactionType);

        /// <summary>
        /// Get predicted engines for preloading based on current context
        /// </summary>
        Task<IEnumerable<PredictedEngine>> GetPredictedEnginesAsync(AIEngine? currentEngine = null);

        /// <summary>
        /// Update prediction model with recent interactions
        /// </summary>
        Task UpdateModelAsync();

        /// <summary>
        /// Get prediction statistics
        /// </summary>
        PredictionStatistics GetStatistics();

        /// <summary>
        /// Clear prediction history
        /// </summary>
        Task ClearHistoryAsync();

        /// <summary>
        /// Export prediction model
        /// </summary>
        Task<string> ExportModelAsync();

        /// <summary>
        /// Import prediction model
        /// </summary>
        Task ImportModelAsync(string modelData);
    }

    /// <summary>
    /// Settings for predictive preloading configuration
    /// </summary>
    public class PredictivePreloadingSettings
    {
        /// <summary>
        /// Maximum number of interactions to keep in history
        /// </summary>
        public int MaxHistorySize { get; set; } = 1000;

        /// <summary>
        /// Number of engines to predict for preloading
        /// </summary>
        public int PredictionCount { get; set; } = 3;

        /// <summary>
        /// Minimum confidence score for predictions
        /// </summary>
        public double MinConfidenceScore { get; set; } = 0.3;

        /// <summary>
        /// Weight for time-based decay of interactions
        /// </summary>
        public double TimeDecayWeight { get; set; } = 0.1;

        /// <summary>
        /// Weight for frequency-based scoring
        /// </summary>
        public double FrequencyWeight { get; set; } = 0.4;

        /// <summary>
        /// Weight for recency-based scoring
        /// </summary>
        public double RecencyWeight { get; set; } = 0.3;

        /// <summary>
        /// Weight for context-based scoring
        /// </summary>
        public double ContextWeight { get; set; } = 0.2;

        /// <summary>
        /// How often to update the prediction model
        /// </summary>
        public TimeSpan ModelUpdateInterval { get; set; } = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Whether to enable time-of-day patterns
        /// </summary>
        public bool EnableTimePatterns { get; set; } = true;

        /// <summary>
        /// Whether to enable day-of-week patterns
        /// </summary>
        public bool EnableDayPatterns { get; set; } = true;

        /// <summary>
        /// Whether to enable sequence patterns
        /// </summary>
        public bool EnableSequencePatterns { get; set; } = true;

        /// <summary>
        /// Whether to persist prediction data
        /// </summary>
        public bool PersistPredictionData { get; set; } = true;

        /// <summary>
        /// Default settings
        /// </summary>
        public static PredictivePreloadingSettings Default => new();

        /// <summary>
        /// Aggressive prediction settings
        /// </summary>
        public static PredictivePreloadingSettings Aggressive => new()
        {
            PredictionCount = 5,
            MinConfidenceScore = 0.2,
            FrequencyWeight = 0.5,
            RecencyWeight = 0.3,
            ContextWeight = 0.2,
            ModelUpdateInterval = TimeSpan.FromMinutes(2)
        };

        /// <summary>
        /// Conservative prediction settings
        /// </summary>
        public static PredictivePreloadingSettings Conservative => new()
        {
            PredictionCount = 2,
            MinConfidenceScore = 0.5,
            FrequencyWeight = 0.3,
            RecencyWeight = 0.4,
            ContextWeight = 0.3,
            ModelUpdateInterval = TimeSpan.FromMinutes(10)
        };
    }

    /// <summary>
    /// Types of user interactions with engines
    /// </summary>
    public enum UserInteractionType
    {
        Switch,
        Refresh,
        Navigate,
        Search,
        LongSession,
        QuickSwitch
    }

    /// <summary>
    /// Represents a predicted engine with confidence score
    /// </summary>
    public class PredictedEngine
    {
        public AIEngine Engine { get; set; } = null!;
        public double ConfidenceScore { get; set; }
        public string PredictionReason { get; set; } = string.Empty;
        public DateTime PredictedAt { get; set; } = DateTime.Now;
        public PredictionFactors Factors { get; set; } = new();
    }

    /// <summary>
    /// Factors contributing to prediction
    /// </summary>
    public class PredictionFactors
    {
        public double FrequencyScore { get; set; }
        public double RecencyScore { get; set; }
        public double ContextScore { get; set; }
        public double TimePatternScore { get; set; }
        public double SequenceScore { get; set; }
    }

    /// <summary>
    /// Statistics about prediction accuracy and performance
    /// </summary>
    public class PredictionStatistics
    {
        public int TotalPredictions { get; set; }
        public int CorrectPredictions { get; set; }
        public double AccuracyRate => TotalPredictions > 0 ? (double)CorrectPredictions / TotalPredictions : 0;
        public int TotalInteractions { get; set; }
        public DateTime LastModelUpdate { get; set; }
        public TimeSpan AveragePredictionTime { get; set; }
        public Dictionary<string, int> EngineFrequency { get; set; } = new();
        public Dictionary<string, double> EngineConfidence { get; set; } = new();
    }

    /// <summary>
    /// Event args for model updated event
    /// </summary>
    public class PredictionModelUpdatedEventArgs : EventArgs
    {
        public DateTime UpdateTime { get; set; }
        public int InteractionsProcessed { get; set; }
        public double ModelAccuracy { get; set; }
    }

    /// <summary>
    /// Event args for engines predicted event
    /// </summary>
    public class EnginesPredictedEventArgs : EventArgs
    {
        public IEnumerable<PredictedEngine> PredictedEngines { get; set; } = Enumerable.Empty<PredictedEngine>();
        public AIEngine? CurrentEngine { get; set; }
        public DateTime PredictionTime { get; set; }
    }
}
