# 🚀 Quick Start Guide

Get up and running with Smart Browser AI in under 5 minutes!

## 📦 Installation

### Windows 10/11 (Portable - Recommended)

1. **Download** the latest release:
   - Go to [Releases](https://github.com/yourusername/SmartBrowserAI/releases)
   - Download `SmartBrowserAI-win-x64-portable.zip`

2. **Extract** the ZIP file to your preferred location:
   ```
   C:\Program Files\SmartBrowserAI\
   or
   C:\Users\YourName\Apps\SmartBrowserAI\
   ```

3. **Run** the application:
   - Double-click `SmartBrowserAI.exe`
   - That's it! No installation required.

### First Launch

On first launch, the application will:
- ✅ Check for WebView2 Runtime (auto-install if needed)
- ✅ Create settings folder in `%APPDATA%\SmartBrowserAI\`
- ✅ Load default AI engines list
- ✅ Show the main window and floating toggle

## 🎯 Basic Usage

### 1. Select an AI Engine

Click any engine from the sidebar:
- **ChatGPT** - For general conversations
- **Claude** - For detailed analysis
- **Gemini** - For multimodal tasks
- **Perplexity** - For research with sources

### 2. Use the Search

Type in the search box to find engines quickly:
```
Search: "code" → Shows v0.dev, Bolt.new, Replit AI, etc.
Search: "image" → Shows DALL-E, Remove.bg, Canva, etc.
```

### 3. Filter by Category

Use the dropdown to filter engines:
- 💬 Conversational AI
- 🔒 Privacy Search
- 🎨 Design & Creativity
- 🔧 Developer Tools
- And more...

### 4. Floating Toggle

The small floating button:
- **Click** to show/hide main window
- **Drag** to reposition
- **Always on top** for quick access

## ⌨️ Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl + F` | Focus search box |
| `Ctrl + Tab` | Next engine |
| `Ctrl + Shift + Tab` | Previous engine |
| `F5` | Reload current page |
| `Ctrl + F5` | Hard refresh (clear cache) |
| `Ctrl + Home` | Reset to engine home |
| `Esc` | Clear search |

## 🎨 Interface Overview

```
┌─────────────────────────────────────────────────┐
│  [☰] Smart Browser AI        [Search Box]  [×] │
├──────────┬──────────────────────────────────────┤
│          │                                      │
│ Sidebar  │        WebView Content               │
│          │                                      │
│ • Engine │    (AI Engine Interface Loads Here) │
│ • Engine │                                      │
│ • Engine │                                      │
│          │                                      │
│ [Filter] │                                      │
│          │                                      │
└──────────┴──────────────────────────────────────┘
```

## 💡 Pro Tips

### 1. Quick Switching
- Sessions are automatically saved
- Switch between engines without losing your work
- Last used engine is restored on app restart

### 2. Memory Management
- The app uses a single WebView for all engines
- Inactive sessions are cached intelligently
- Memory is automatically cleaned up

### 3. Refresh Options
Right-click on the page for refresh options:
- **Reload** - Standard refresh
- **Reset to Home** - Go back to engine homepage
- **Hard Refresh** - Clear cache and reload
- **Force Refresh** - Force reload ignoring cache

### 4. Minimize Behavior
- Closing the window minimizes to tray
- Use the floating toggle to bring it back
- Or click the tray icon

### 5. Multiple Monitors
- Drag the floating toggle to any monitor
- Position it where it's most convenient
- It remembers its position

## 🔧 Configuration

### Settings Location
```
%APPDATA%\SmartBrowserAI\
├── settings.json          # App settings
├── sessions\              # Saved sessions
│   ├── chatgpt.json
│   ├── claude.json
│   └── ...
└── logs\                  # Application logs
```

### Performance Tuning

For low-end devices:
- Reduce cached sessions (default: 5)
- Disable preloading
- Lower memory limits

For high-end devices:
- Increase cached sessions (up to 10)
- Enable preloading
- Higher memory limits

## 🐛 Troubleshooting

### WebView2 Not Found
**Solution**: Download and install [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/)

### High Memory Usage
**Solution**: 
1. Close unused engines
2. Use "Hard Refresh" to clear cache
3. Restart the application

### Engine Not Loading
**Solution**:
1. Check internet connection
2. Try "Reset to Home"
3. Clear cache with "Hard Refresh"

### Floating Toggle Disappeared
**Solution**:
1. Close and restart the app
2. It will reset to default position

## 📚 Next Steps

- Read the full [README.md](README.md) for detailed features
- Check [SMART_SESSION_MANAGER_README.md](SMART_SESSION_MANAGER_README.md) for technical details
- See [CONTRIBUTING.md](CONTRIBUTING.md) to contribute
- Report issues on [GitHub Issues](https://github.com/yourusername/SmartBrowserAI/issues)

## 🎉 You're Ready!

Start exploring 60+ AI engines in one place. Happy browsing! 🚀

---

**Need help?** Open an issue or start a discussion on GitHub.
