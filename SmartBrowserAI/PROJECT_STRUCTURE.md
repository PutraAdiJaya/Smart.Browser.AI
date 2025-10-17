# 📁 Project Structure

This document describes the organization and architecture of Smart Browser AI.

## 🏗️ Directory Structure

```
SmartBrowserAI/
│
├── .github/                      # GitHub configuration
│   └── workflows/
│       └── build.yml            # CI/CD workflow
│
├── Assets/                       # Application resources
│   ├── app-icon.ico             # Application icon
│   ├── app.ico                  # Alternative icon
│   └── app.png                  # PNG icon for README
│
├── Controls/                     # Custom WPF controls
│   └── VisualFeedbackManager.cs # Visual feedback system
│
├── Converters/                   # XAML value converters
│   └── [Value converters]       # Data binding converters
│
├── Helpers/                      # Helper classes
│   ├── CategoryHelper.cs        # Category management
│   └── [Other helpers]          # Utility helpers
│
├── Models/                       # Data models
│   ├── AIEngine.cs              # AI engine model
│   ├── EngineCategory.cs        # Category enumeration
│   ├── WebViewSessionState.cs  # Session state model
│   └── SessionCacheSettings.cs  # Cache configuration
│
├── Services/                     # Business logic services
│   ├── ISmartWebViewManager.cs  # WebView manager interface
│   ├── SmartWebViewManager.cs   # WebView manager implementation
│   ├── ISessionPersistenceService.cs  # Persistence interface
│   ├── SessionPersistenceService.cs   # Persistence implementation
│   ├── ILoggingService.cs       # Logging interface
│   ├── LoggingService.cs        # Logging implementation
│   ├── ISettingsService.cs      # Settings interface
│   └── SettingsService.cs       # Settings implementation
│
├── Utils/                        # Utility classes
│   └── [Utility classes]        # Common utilities
│
├── ViewModels/                   # MVVM view models
│   └── [View models]            # Data context for views
│
├── Views/                        # WPF views
│   ├── UserControls/            # Reusable user controls
│   └── Windows/                 # Window views
│
├── Properties/                   # Project properties
│   └── AssemblyInfo.cs          # Assembly information
│
├── bin/                          # Build output (gitignored)
├── obj/                          # Build intermediate (gitignored)
├── publish/                      # Publish output (gitignored)
│
├── App.xaml                      # Application definition
├── App.xaml.cs                   # Application code-behind
├── MainWindow.xaml               # Main window UI
├── MainWindow.xaml.cs            # Main window logic
├── FloatingToggleWindow.xaml     # Floating button UI
├── FloatingToggleWindow.xaml.cs  # Floating button logic
├── AssemblyInfo.cs               # Assembly metadata
│
├── SmartBrowserAI.csproj         # Project file
│
├── .gitignore                    # Git ignore rules
├── README.md                     # Main documentation
├── QUICKSTART.md                 # Quick start guide
├── CONTRIBUTING.md               # Contribution guidelines
├── CHANGELOG.md                  # Version history
├── LICENSE                       # MIT License
├── PROJECT_STRUCTURE.md          # This file
├── SMART_SESSION_MANAGER_README.md  # Technical docs
│
├── build.ps1                     # PowerShell build script
└── build.cmd                     # CMD build wrapper
```

## 🎯 Core Components

### Application Entry Point
- **App.xaml/App.xaml.cs**: Application initialization, single instance enforcement, window management

### Main Windows
- **MainWindow**: Primary application window with sidebar and WebView
- **FloatingToggleWindow**: Always-on-top quick access button

### Services Layer

#### Smart WebView Manager
- **Purpose**: Manages single WebView2 instance for all engines
- **Features**: Session caching, memory optimization, engine switching
- **Location**: `Services/SmartWebViewManager.cs`

#### Session Persistence Service
- **Purpose**: Save/load session data to/from disk
- **Features**: JSON serialization, compression, cleanup
- **Location**: `Services/SessionPersistenceService.cs`

#### Logging Service
- **Purpose**: Application-wide logging
- **Features**: File logging, console output, log levels
- **Location**: `Services/LoggingService.cs`

#### Settings Service
- **Purpose**: Application settings management
- **Features**: JSON-based settings, persistence
- **Location**: `Services/SettingsService.cs`

### Models

#### AIEngine
```csharp
public class AIEngine
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Url { get; set; }
    public string IconPath { get; set; }
    public EngineCategory Category { get; set; }
}
```

#### WebViewSessionState
```csharp
public class WebViewSessionState
{
    public string EngineId { get; set; }
    public string CurrentUrl { get; set; }
    public string Title { get; set; }
    public DateTime LastAccessed { get; set; }
    public int AccessCount { get; set; }
    // ... more properties
}
```

### Helpers

#### CategoryHelper
- **Purpose**: Category management and display
- **Features**: Color mapping, display names, icons
- **Location**: `Helpers/CategoryHelper.cs`

## 🔄 Data Flow

### Engine Selection Flow
```
User clicks engine
    ↓
MainWindow.EngineButton_Click
    ↓
SmartWebViewManager.SwitchToEngineAsync
    ↓
Save current session
    ↓
Load/Create target session
    ↓
Navigate WebView
    ↓
Update UI
```

### Session Persistence Flow
```
Navigation complete
    ↓
SessionStateChanged event
    ↓
Update session state
    ↓
Auto-save timer (2 min)
    ↓
SessionPersistenceService.SaveSessionAsync
    ↓
Write to disk (JSON)
```

### Memory Management Flow
```
Cache limit reached
    ↓
Calculate priority scores
    ↓
Remove lowest priority sessions
    ↓
Cleanup WebView resources
    ↓
Update cache statistics
```

## 🎨 UI Architecture

### XAML Structure
```
MainWindow
├── Header (Title, Search, Controls)
├── Sidebar
│   ├── Category Filter
│   └── Engine List
│       └── Engine Items
└── Content Area
    └── WebView2 Control
```

### Styling
- **Theme**: Dark theme with Material Design
- **Colors**: Purple accent (#A855F7)
- **Animations**: Smooth transitions and fades
- **Responsive**: Adapts to window size

## 🔧 Configuration

### App Settings Location
```
%APPDATA%\SmartBrowserAI\
├── settings.json
├── sessions\
│   ├── chatgpt.json
│   ├── claude.json
│   └── ...
└── logs\
    └── app.log
```

### Build Configuration
- **Target Framework**: .NET 8.0 Windows
- **Runtime**: win-x64
- **Self-contained**: Yes
- **Single File**: No (for better performance)
- **Ready to Run**: Yes (AOT compilation)

## 📦 Dependencies

### NuGet Packages
```xml
<PackageReference Include="Microsoft.Web.WebView2" Version="1.0.3351.48" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.2" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
<PackageReference Include="MaterialDesignThemes" Version="4.9.0" />
```

## 🚀 Build Process

### Development Build
```bash
dotnet build --configuration Debug
```

### Release Build
```bash
dotnet build --configuration Release
```

### Publish Portable
```bash
.\build.ps1 -Publish -CreateZip
```

### CI/CD
- **Platform**: GitHub Actions
- **Triggers**: Push to main, tags, PRs
- **Outputs**: Portable ZIP, GitHub Release

## 🧪 Testing Strategy

### Unit Tests (Planned)
- Service layer tests
- Model validation tests
- Helper function tests

### Integration Tests (Planned)
- WebView integration
- Session persistence
- Memory management

### Manual Testing
- Engine switching
- Session restoration
- Memory usage
- UI responsiveness

## 📊 Performance Metrics

### Memory Usage
- **Single WebView**: ~100MB
- **Cached Session**: ~1-5MB each
- **Total (5 cached)**: ~125MB

### Speed
- **Engine Switch**: <500ms (cached)
- **Session Save**: <50ms
- **Session Load**: <100ms
- **App Startup**: <2s

## 🔐 Security Considerations

- **WebView2 Sandbox**: Isolated browser context
- **No Data Collection**: All data stored locally
- **HTTPS Only**: Secure connections to AI engines
- **Session Encryption**: Planned for future

## 🗺️ Future Architecture

### Planned Improvements
- **Plugin System**: Allow custom engines
- **Theme Engine**: Customizable themes
- **Multi-WebView Pool**: For better performance
- **Cloud Sync**: Optional cloud backup
- **Extension API**: Browser extension support

---

**Last Updated**: 2025-01-17
**Version**: 1.0.0
