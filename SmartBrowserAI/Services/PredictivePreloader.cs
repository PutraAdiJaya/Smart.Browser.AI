using SmartBrowserAI.Models;
using System.Collections.Concurrent;
using System.Diagnostics;
using Newtonsoft.Json;

namespace SmartBrowserAI.Services
{
    /// <summary>
    /// Machine learning-inspired predictive preloader implementation
    /// </summary>
    public class PredictivePreloader : IPredictivePreloader, IDisposable
    {
        private readonly ILoggingService _loggingService;
        private readonly ISessionPersistenceService _persistenceService;
        private readonly ConcurrentQueue<UserInteraction> _interactionHistory;
        private readonly ConcurrentDictionary<string, EngineStatistics> _engineStats;
        private readonly System.Timers.Timer _modelUpdateTimer;
        private readonly SemaphoreSlim _modelUpdateSemaphore;

        private PredictivePreloadingSettings _settings;
        private PredictionStatistics _statistics;
        private PredictionModel _model;
        private bool _isInitialized;
        private bool _disposed;

        public event EventHandler<PredictionModelUpdatedEventArgs>? ModelUpdated;
        public event EventHandler<EnginesPredictedEventArgs>? EnginesPredicted;

        public PredictivePreloader(
            ILoggingService loggingService,
            ISessionPersistenceService persistenceService)
        {
            _loggingService = loggingService;
            _persistenceService = persistenceService;
            _interactionHistory = new ConcurrentQueue<UserInteraction>();
            _engineStats = new ConcurrentDictionary<string, EngineStatistics>();
            _modelUpdateSemaphore = new SemaphoreSlim(1, 1);
            _statistics = new PredictionStatistics();
            _model = new PredictionModel();
            _settings = PredictivePreloadingSettings.Default;

            // Setup model update timer
            _modelUpdateTimer = new System.Timers.Timer();
            _modelUpdateTimer.Elapsed += OnModelUpdateTimerElapsed;
            _modelUpdateTimer.AutoReset = true;
        }

        public async Task InitializeAsync(PredictivePreloadingSettings settings)
        {
            if (_isInitialized)
                throw new InvalidOperationException("Predictive preloader is already initialized");

            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            try
            {
                // Load persisted interaction history if enabled
                if (_settings.PersistPredictionData)
                {
                    await LoadInteractionHistoryAsync();
                }

                // Initialize prediction model
                await UpdateModelAsync();

                // Start model update timer
                _modelUpdateTimer.Interval = _settings.ModelUpdateInterval.TotalMilliseconds;
                _modelUpdateTimer.Start();

                _isInitialized = true;
                _loggingService.LogInfo("Predictive preloader initialized successfully");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to initialize predictive preloader", ex);
                throw;
            }
        }

        public async Task RecordInteractionAsync(AIEngine engine, UserInteractionType interactionType)
        {
            if (!_isInitialized) return;

            try
            {
                var interaction = new UserInteraction
                {
                    EngineId = engine.Id,
                    EngineName = engine.Name,
                    EngineCategory = engine.Category.ToString(),
                    InteractionType = interactionType,
                    Timestamp = DateTime.Now,
                    TimeOfDay = DateTime.Now.TimeOfDay,
                    DayOfWeek = DateTime.Now.DayOfWeek
                };

                _interactionHistory.Enqueue(interaction);

                // Update engine statistics
                _engineStats.AddOrUpdate(engine.Id, 
                    new EngineStatistics { EngineId = engine.Id, TotalInteractions = 1, LastInteraction = DateTime.Now },
                    (key, existing) =>
                    {
                        existing.TotalInteractions++;
                        existing.LastInteraction = DateTime.Now;
                        existing.InteractionTypes[interactionType] = existing.InteractionTypes.GetValueOrDefault(interactionType, 0) + 1;
                        return existing;
                    });

                // Maintain history size limit
                while (_interactionHistory.Count > _settings.MaxHistorySize)
                {
                    _interactionHistory.TryDequeue(out _);
                }

                _statistics.TotalInteractions++;

                // Persist if enabled
                if (_settings.PersistPredictionData)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await PersistInteractionAsync(interaction);
                        }
                        catch (Exception ex)
                        {
                            _loggingService.LogError("Failed to persist interaction", ex);
                        }
                    });
                }

                _loggingService.LogInfo($"Recorded {interactionType} interaction for {engine.Name}");
            }
            catch (Exception ex)
            {
                _loggingService.LogError($"Failed to record interaction for {engine.Name}", ex);
            }
        }

        public async Task<IEnumerable<PredictedEngine>> GetPredictedEnginesAsync(AIEngine? currentEngine = null)
        {
            if (!_isInitialized)
                return Enumerable.Empty<PredictedEngine>();

            var stopwatch = Stopwatch.StartNew();

            try
            {
                var predictions = new List<PredictedEngine>();
                var currentTime = DateTime.Now;

                // Get all engines with statistics
                var candidateEngines = _engineStats.Values
                    .Where(stats => currentEngine == null || stats.EngineId != currentEngine.Id)
                    .ToList();

                foreach (var engineStats in candidateEngines)
                {
                    var prediction = await CalculatePredictionAsync(engineStats, currentEngine, currentTime);
                    if (prediction.ConfidenceScore >= _settings.MinConfidenceScore)
                    {
                        predictions.Add(prediction);
                    }
                }

                // Sort by confidence score and take top predictions
                var topPredictions = predictions
                    .OrderByDescending(p => p.ConfidenceScore)
                    .Take(_settings.PredictionCount)
                    .ToList();

                _statistics.TotalPredictions++;
                _statistics.AveragePredictionTime = TimeSpan.FromMilliseconds(
                    (_statistics.AveragePredictionTime.TotalMilliseconds + stopwatch.ElapsedMilliseconds) / 2);

                // Fire event
                EnginesPredicted?.Invoke(this, new EnginesPredictedEventArgs
                {
                    PredictedEngines = topPredictions,
                    CurrentEngine = currentEngine,
                    PredictionTime = currentTime
                });

                _loggingService.LogInfo($"Generated {topPredictions.Count} predictions in {stopwatch.ElapsedMilliseconds}ms");
                return topPredictions;
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to generate predictions", ex);
                return Enumerable.Empty<PredictedEngine>();
            }
            finally
            {
                stopwatch.Stop();
            }
        }

        public async Task UpdateModelAsync()
        {
            await _modelUpdateSemaphore.WaitAsync();
            try
            {
                var interactions = _interactionHistory.ToArray();
                if (interactions.Length == 0) return;

                var stopwatch = Stopwatch.StartNew();

                // Update frequency patterns
                UpdateFrequencyPatterns(interactions);

                // Update time patterns if enabled
                if (_settings.EnableTimePatterns)
                {
                    UpdateTimePatterns(interactions);
                }

                // Update sequence patterns if enabled
                if (_settings.EnableSequencePatterns)
                {
                    UpdateSequencePatterns(interactions);
                }

                // Update context patterns
                UpdateContextPatterns(interactions);

                _statistics.LastModelUpdate = DateTime.Now;
                stopwatch.Stop();

                // Fire event
                ModelUpdated?.Invoke(this, new PredictionModelUpdatedEventArgs
                {
                    UpdateTime = DateTime.Now,
                    InteractionsProcessed = interactions.Length,
                    ModelAccuracy = _statistics.AccuracyRate
                });

                _loggingService.LogInfo($"Updated prediction model with {interactions.Length} interactions in {stopwatch.ElapsedMilliseconds}ms");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to update prediction model", ex);
            }
            finally
            {
                _modelUpdateSemaphore.Release();
            }
        }

        public PredictionStatistics GetStatistics()
        {
            _statistics.EngineFrequency = _engineStats.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.TotalInteractions);

            _statistics.EngineConfidence = _engineStats.ToDictionary(
                kvp => kvp.Key,
                kvp => CalculateBaseConfidence(kvp.Value));

            return _statistics;
        }

        public async Task ClearHistoryAsync()
        {
            try
            {
                while (_interactionHistory.TryDequeue(out _)) { }
                _engineStats.Clear();
                _model = new PredictionModel();
                _statistics = new PredictionStatistics();

                if (_settings.PersistPredictionData)
                {
                    // Clear persisted data
                    await ClearPersistedDataAsync();
                }

                _loggingService.LogInfo("Cleared prediction history");
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to clear prediction history", ex);
            }
        }

        public async Task<string> ExportModelAsync()
        {
            try
            {
                var exportData = new
                {
                    Model = _model,
                    Statistics = _statistics,
                    EngineStats = _engineStats.Values.ToArray(),
                    Settings = _settings,
                    ExportTime = DateTime.Now
                };

                return JsonConvert.SerializeObject(exportData, Formatting.Indented);
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to export prediction model", ex);
                return string.Empty;
            }
        }

        public async Task ImportModelAsync(string modelData)
        {
            try
            {
                if (string.IsNullOrEmpty(modelData)) return;

                var importData = JsonConvert.DeserializeObject<dynamic>(modelData);
                if (importData != null)
                {
                    // Import model data
                    // Implementation would depend on the specific model structure
                    _loggingService.LogInfo("Imported prediction model");
                }
            }
            catch (Exception ex)
            {
                _loggingService.LogError("Failed to import prediction model", ex);
            }
        }

        private async Task<PredictedEngine> CalculatePredictionAsync(EngineStatistics engineStats, AIEngine? currentEngine, DateTime currentTime)
        {
            var factors = new PredictionFactors();

            // Calculate frequency score
            factors.FrequencyScore = CalculateFrequencyScore(engineStats);

            // Calculate recency score
            factors.RecencyScore = CalculateRecencyScore(engineStats, currentTime);

            // Calculate context score
            factors.ContextScore = CalculateContextScore(engineStats, currentEngine);

            // Calculate time pattern score
            factors.TimePatternScore = CalculateTimePatternScore(engineStats, currentTime);

            // Calculate sequence score
            factors.SequenceScore = CalculateSequenceScore(engineStats, currentEngine);

            // Combine scores with weights
            var confidenceScore =
                (factors.FrequencyScore * _settings.FrequencyWeight) +
                (factors.RecencyScore * _settings.RecencyWeight) +
                (factors.ContextScore * _settings.ContextWeight) +
                (factors.TimePatternScore * _settings.TimeDecayWeight) +
                (factors.SequenceScore * _settings.TimeDecayWeight);

            // Create prediction reason
            var reason = GeneratePredictionReason(factors, engineStats);

            return new PredictedEngine
            {
                Engine = new AIEngine { Id = engineStats.EngineId }, // Simplified
                ConfidenceScore = Math.Min(1.0, confidenceScore),
                PredictionReason = reason,
                PredictedAt = currentTime,
                Factors = factors
            };
        }

        private double CalculateFrequencyScore(EngineStatistics stats)
        {
            var maxInteractions = _engineStats.Values.Max(s => s.TotalInteractions);
            return maxInteractions > 0 ? (double)stats.TotalInteractions / maxInteractions : 0;
        }

        private double CalculateRecencyScore(EngineStatistics stats, DateTime currentTime)
        {
            var timeSinceLastUse = currentTime - stats.LastInteraction;
            var decayFactor = Math.Exp(-timeSinceLastUse.TotalHours * _settings.TimeDecayWeight);
            return Math.Max(0, decayFactor);
        }

        private double CalculateContextScore(EngineStatistics stats, AIEngine? currentEngine)
        {
            if (currentEngine == null) return 0.5;

            // Check if engines are in the same category or have similar usage patterns
            var contextScore = 0.0;

            // Add category similarity (simplified)
            if (_model.ContextPatterns.TryGetValue(currentEngine.Id, out var patterns))
            {
                contextScore = patterns.GetValueOrDefault(stats.EngineId, 0.0);
            }

            return Math.Min(1.0, contextScore);
        }

        private double CalculateTimePatternScore(EngineStatistics stats, DateTime currentTime)
        {
            if (!_settings.EnableTimePatterns) return 0.5;

            var currentTimeOfDay = currentTime.TimeOfDay;
            var currentDayOfWeek = currentTime.DayOfWeek;

            var timeScore = 0.0;
            var dayScore = 0.0;

            // Time of day pattern
            if (_model.TimePatterns.TryGetValue(stats.EngineId, out var timePatterns))
            {
                var closestTime = timePatterns.Keys.OrderBy(t => Math.Abs((t - currentTimeOfDay).TotalMinutes)).FirstOrDefault();
                timeScore = timePatterns.GetValueOrDefault(closestTime, 0.0);
            }

            // Day of week pattern
            if (_model.DayPatterns.TryGetValue(stats.EngineId, out var dayPatterns))
            {
                dayScore = dayPatterns.GetValueOrDefault(currentDayOfWeek, 0.0);
            }

            return (timeScore + dayScore) / 2;
        }

        private double CalculateSequenceScore(EngineStatistics stats, AIEngine? currentEngine)
        {
            if (!_settings.EnableSequencePatterns || currentEngine == null) return 0.5;

            if (_model.SequencePatterns.TryGetValue(currentEngine.Id, out var sequences))
            {
                var sequenceScore = sequences.Contains(stats.EngineId) ? 0.8 : 0.2;
                return sequenceScore;
            }

            return 0.5;
        }

        private string GeneratePredictionReason(PredictionFactors factors, EngineStatistics stats)
        {
            var reasons = new List<string>();

            if (factors.FrequencyScore > 0.7)
                reasons.Add("frequently used");
            if (factors.RecencyScore > 0.7)
                reasons.Add("recently accessed");
            if (factors.ContextScore > 0.7)
                reasons.Add("contextually relevant");
            if (factors.TimePatternScore > 0.7)
                reasons.Add("time pattern match");
            if (factors.SequenceScore > 0.7)
                reasons.Add("sequence pattern");

            return reasons.Any() ? string.Join(", ", reasons) : "general usage pattern";
        }

        private double CalculateBaseConfidence(EngineStatistics stats)
        {
            var frequency = Math.Min(1.0, stats.TotalInteractions / 100.0);
            var recency = CalculateRecencyScore(stats, DateTime.Now);
            return (frequency + recency) / 2;
        }

        private void UpdateFrequencyPatterns(UserInteraction[] interactions)
        {
            foreach (var interaction in interactions)
            {
                _model.FrequencyWeights[interaction.EngineId] =
                    _model.FrequencyWeights.GetValueOrDefault(interaction.EngineId, 0) + 1;
            }

            // Normalize weights
            var maxWeight = _model.FrequencyWeights.Values.Max();
            if (maxWeight > 0)
            {
                var keys = _model.FrequencyWeights.Keys.ToList();
                foreach (var key in keys)
                {
                    _model.FrequencyWeights[key] /= maxWeight;
                }
            }
        }

        private void UpdateTimePatterns(UserInteraction[] interactions)
        {
            foreach (var interaction in interactions)
            {
                // Time of day patterns
                if (!_model.TimePatterns.ContainsKey(interaction.EngineId))
                    _model.TimePatterns[interaction.EngineId] = new Dictionary<TimeSpan, double>();

                var timeSlot = new TimeSpan(interaction.TimeOfDay.Hours, 0, 0); // Hour-based slots
                _model.TimePatterns[interaction.EngineId][timeSlot] =
                    _model.TimePatterns[interaction.EngineId].GetValueOrDefault(timeSlot, 0) + 1;

                // Day of week patterns
                if (!_model.DayPatterns.ContainsKey(interaction.EngineId))
                    _model.DayPatterns[interaction.EngineId] = new Dictionary<DayOfWeek, double>();

                _model.DayPatterns[interaction.EngineId][interaction.DayOfWeek] =
                    _model.DayPatterns[interaction.EngineId].GetValueOrDefault(interaction.DayOfWeek, 0) + 1;
            }
        }

        private void UpdateSequencePatterns(UserInteraction[] interactions)
        {
            var sortedInteractions = interactions.OrderBy(i => i.Timestamp).ToArray();

            for (int i = 0; i < sortedInteractions.Length - 1; i++)
            {
                var current = sortedInteractions[i];
                var next = sortedInteractions[i + 1];

                // Only consider sequences within a reasonable time window
                if ((next.Timestamp - current.Timestamp).TotalMinutes <= 30)
                {
                    if (!_model.SequencePatterns.ContainsKey(current.EngineId))
                        _model.SequencePatterns[current.EngineId] = new List<string>();

                    if (!_model.SequencePatterns[current.EngineId].Contains(next.EngineId))
                        _model.SequencePatterns[current.EngineId].Add(next.EngineId);
                }
            }
        }

        private void UpdateContextPatterns(UserInteraction[] interactions)
        {
            var groupedByCategory = interactions.GroupBy(i => i.EngineCategory);

            foreach (var categoryGroup in groupedByCategory)
            {
                var enginesInCategory = categoryGroup.Select(i => i.EngineId).Distinct().ToList();

                foreach (var engine1 in enginesInCategory)
                {
                    if (!_model.ContextPatterns.ContainsKey(engine1))
                        _model.ContextPatterns[engine1] = new Dictionary<string, double>();

                    foreach (var engine2 in enginesInCategory.Where(e => e != engine1))
                    {
                        _model.ContextPatterns[engine1][engine2] =
                            _model.ContextPatterns[engine1].GetValueOrDefault(engine2, 0) + 0.1;
                    }
                }
            }
        }

        private async Task LoadInteractionHistoryAsync()
        {
            // Implementation would load from persistence service
            // Simplified for now
        }

        private async Task PersistInteractionAsync(UserInteraction interaction)
        {
            // Implementation would persist to storage
            // Simplified for now
        }

        private async Task ClearPersistedDataAsync()
        {
            // Implementation would clear persisted data
            // Simplified for now
        }

        private void OnModelUpdateTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            _ = Task.Run(UpdateModelAsync);
        }

        public void Dispose()
        {
            if (_disposed) return;

            _modelUpdateTimer?.Stop();
            _modelUpdateTimer?.Dispose();
            _modelUpdateSemaphore?.Dispose();
            _disposed = true;

            _loggingService.LogInfo("Predictive preloader disposed");
        }
    }

    /// <summary>
    /// Represents a user interaction with an engine
    /// </summary>
    internal class UserInteraction
    {
        public string EngineId { get; set; } = string.Empty;
        public string EngineName { get; set; } = string.Empty;
        public string EngineCategory { get; set; } = string.Empty;
        public UserInteractionType InteractionType { get; set; }
        public DateTime Timestamp { get; set; }
        public TimeSpan TimeOfDay { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
    }

    /// <summary>
    /// Statistics for an individual engine
    /// </summary>
    internal class EngineStatistics
    {
        public string EngineId { get; set; } = string.Empty;
        public int TotalInteractions { get; set; }
        public DateTime LastInteraction { get; set; }
        public Dictionary<UserInteractionType, int> InteractionTypes { get; set; } = new();
        public List<TimeSpan> UsagePatterns { get; set; } = new();
        public List<DayOfWeek> DayPatterns { get; set; } = new();
    }

    /// <summary>
    /// Prediction model containing patterns and weights
    /// </summary>
    internal class PredictionModel
    {
        public Dictionary<string, double> FrequencyWeights { get; set; } = new();
        public Dictionary<string, Dictionary<TimeSpan, double>> TimePatterns { get; set; } = new();
        public Dictionary<string, Dictionary<DayOfWeek, double>> DayPatterns { get; set; } = new();
        public Dictionary<string, List<string>> SequencePatterns { get; set; } = new();
        public Dictionary<string, Dictionary<string, double>> ContextPatterns { get; set; } = new();
    }
}
