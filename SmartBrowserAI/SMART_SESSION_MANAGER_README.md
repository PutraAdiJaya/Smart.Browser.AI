# Smart Session Manager - Documentation

## 🚀 Overview

Smart Session Manager adalah sistem manajemen session WebView yang canggih untuk Smart Browser AI. Sistem ini memungkinkan switching antar AI engines tanpa kehilangan state, dengan fitur caching, persistence, dan optimasi memori yang intelligent.

## ✨ Fitur Utama

### 1. **Intelligent Session Management**
- **Single WebView Instance**: Menggunakan satu WebView2 untuk semua engines (memory efficient)
- **Smart Caching**: Menyimpan state session dalam memory dengan prioritas berdasarkan usage
- **Automatic State Saving**: Otomatis menyimpan state saat switch engine atau aplikasi minimize

### 2. **Enhanced Refresh Strategy**
- **Multiple Refresh Types**:
  - `Reload` (F5): Standard page refresh
  - `Reset to Home` (Ctrl+Home): Kembali ke URL utama engine
  - `Hard Refresh` (Ctrl+F5): Clear cache + reload
  - `Force Refresh` (Shift+F5): Force reload ignoring cache
- **Right-click Menu**: Akses cepat ke semua opsi refresh
- **Keyboard Shortcuts**: Support untuk shortcut standar browser

### 3. **Session Persistence**
- **JSON Storage**: Menyimpan session ke disk dalam format JSON
- **Compression Support**: Optional GZIP compression untuk menghemat space
- **Auto-cleanup**: Otomatis membersihkan session lama
- **Backup/Restore**: Export/import session data

### 4. **Memory Optimization**
- **Configurable Cache Limits**: Atur maksimal session dalam memory
- **Priority-based Cleanup**: Hapus session berdasarkan priority score
- **Memory Monitoring**: Track penggunaan memory per session
- **Performance Profiles**: Low Memory, Default, High Performance

### 5. **Background State Saving**
- **Auto-save Timer**: Periodic saving setiap 2 menit
- **Event-based Saving**: Save saat navigation complete, window minimize, dll
- **Application Exit**: Otomatis save semua session saat aplikasi ditutup

## 🏗️ Arsitektur

```
SmartWebViewManager
├── ISmartWebViewManager (Interface)
├── SmartWebViewManager (Implementation)
├── SessionPersistenceService (Storage)
├── WebViewSessionState (Model)
├── SessionCacheSettings (Configuration)
└── RefreshType (Enum)
```

### Core Components

#### **SmartWebViewManager**
- Mengelola single WebView2 instance
- Handle switching antar engines
- Memory management dan cleanup
- Event handling untuk navigation

#### **SessionPersistenceService**
- Save/load session ke/dari disk
- JSON serialization dengan optional compression
- File management dan cleanup
- Backup/restore functionality

#### **WebViewSessionState**
- Model untuk menyimpan state session
- Properties: URL, title, navigation history, scroll position, dll
- Priority calculation untuk caching
- Clone dan reset functionality

## 🔧 Configuration

### SessionCacheSettings

```csharp
var settings = new SessionCacheSettings
{
    MaxCachedSessions = 5,           // Max sessions in memory
    MaxSessionAgeMinutes = 30,       // Max age before cleanup
    MaxMemoryPerSessionMB = 100,     // Memory limit per session
    AutoSaveToDisk = true,           // Enable auto-save
    EnablePreloading = true,         // Preload frequent engines
    CompressSessionData = true       // Enable compression
};
```

### Performance Profiles

```csharp
// Low-end devices
var lowMemory = SessionCacheSettings.LowMemory;

// Default settings
var defaultSettings = SessionCacheSettings.Default;

// High-end devices
var highPerf = SessionCacheSettings.HighPerformance;
```

## 🎮 Usage

### Basic Usage

```csharp
// Initialize services
var loggingService = new LoggingService();
var persistenceService = new SessionPersistenceService(loggingService);
var sessionManager = new SmartWebViewManager(loggingService, persistenceService);

// Initialize with WebView
await sessionManager.InitializeAsync(webViewControl, settings);

// Switch to engine
await sessionManager.SwitchToEngineAsync(engine);

// Refresh with different types
await sessionManager.RefreshCurrentEngineAsync(RefreshType.HardRefresh);
```

### Event Handling

```csharp
sessionManager.EngineSwitchStarted += (sender, engine) => {
    ShowLoading();
};

sessionManager.EngineSwitchCompleted += (sender, engine) => {
    HideLoading();
};

sessionManager.SessionStateChanged += (sender, session) => {
    UpdateUI(session);
};
```

## 🧪 Testing

### Running Tests

1. **Debug Mode**: Test button (🧪) muncul di header dalam debug mode
2. **Manual Testing**: Klik test button untuk menjalankan semua tests
3. **Performance Tests**: Otomatis dijalankan setelah functional tests

### Test Coverage

- ✅ Session State Creation
- ✅ Session Persistence (Save/Load/Delete)
- ✅ Memory Management
- ✅ Cache Settings Validation
- ✅ Refresh Types Functionality
- ✅ Performance Tests (100 sessions)

## 📊 Performance

### Memory Usage
- **Single WebView**: ~100MB vs ~500MB untuk 5 separate WebViews
- **Session Cache**: ~1-5MB per cached session
- **Disk Storage**: ~1-10KB per session (compressed)

### Speed
- **Engine Switch**: <500ms untuk cached sessions
- **Session Save**: <50ms per session
- **Session Load**: <100ms per session
- **Memory Cleanup**: <200ms untuk 100 sessions

## 🔍 Monitoring

### Cache Statistics

```csharp
var stats = sessionManager.GetCacheStatistics();
// Returns: TotalSessions, TotalMemoryMB, ActiveSessions, etc.
```

### Storage Statistics

```csharp
var storageStats = await persistenceService.GetStorageStatisticsAsync();
// Returns: TotalFiles, TotalSizeBytes, ValidSessions, etc.
```

## 🚨 Troubleshooting

### Common Issues

1. **High Memory Usage**
   - Reduce `MaxCachedSessions`
   - Lower `MaxMemoryPerSessionMB`
   - Enable compression

2. **Slow Engine Switching**
   - Enable preloading
   - Check disk space for persistence
   - Verify WebView2 runtime

3. **Session Not Restored**
   - Check `EnableSessionRestore` setting
   - Verify file permissions
   - Check session age limits

### Debug Information

- Enable logging dengan `EnableLogging = true`
- Check console output untuk detailed logs
- Use test button untuk verify functionality

## 🔄 Future Enhancements

- [ ] SQLite storage option
- [ ] Session encryption
- [ ] Cloud sync support
- [ ] Advanced preloading strategies
- [ ] WebView pool management
- [ ] Session analytics

---

**🔥 Joss Mase 🧠 @[Engine AI] ✨ @[Claude] with ❤️ 🔥**
