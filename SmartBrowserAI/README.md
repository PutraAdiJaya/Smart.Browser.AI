# 🚀 Smart Browser AI

**Smart Browser AI** is a powerful Windows desktop application that provides unified access to 60+ AI engines, search platforms, and productivity tools in a single, elegant interface.

![Smart Browser AI](Assets/app.png)

## ✨ Features

### 🤖 60+ AI Engines & Tools

Access the most popular AI platforms without switching between tabs:

- **Conversational AI** (14): ChatGPT, Claude, Gemini, Copilot, Perplexity, DeepSeek, Grok, Pi, Poe, Character.AI, You.com, Le Chat, Quen, Chat Z.AI
- **Privacy Search Engines** (6): Google, Startpage, Brave Search, Qwant, Swisscows, Mojeek
- **AI Code Generators** (3): v0.dev, Bolt.new, Replit AI
- **Design-to-Code Tools** (3): Locofy.ai, TeleportHQ, Builder.io
- **AI Website Builders** (3): Framer AI, Webflow, Durable AI
- **Creative Tools**: DALL-E, Canva, CapCut, Suno, ElevenLabs
- **Productivity**: DeepL, QuillBot, Grammarly, Remove.bg
- **Developer Tools**: Postman, Apidog, Hugging Face, mgx.dev
- **Security & Research**: Shodan, Pentest-Tools, Have I Been Pwned, Archive.org
- **And many more...**

### 🎯 Smart Features

- **Category Filtering**: Quickly filter engines by category with visual badges
- **Smart Search**: Find any AI engine instantly with real-time search
- **Session Management**: Automatic session persistence and restoration
- **Memory Optimization**: Intelligent memory cleanup for smooth performance
- **Floating Toggle**: Quick access window that stays on top
- **Modern UI**: Beautiful dark theme with smooth animations
- **Single Instance**: Prevents multiple instances from running

### 🔒 Privacy & Performance

- **Local-First**: All settings stored locally
- **No Tracking**: Your browsing stays private
- **Optimized**: Smart memory management and caching
- **Fast Switching**: Instant engine switching with session preservation

## 📋 Requirements

- **OS**: Windows 10/11 (64-bit)
- **.NET**: .NET 8.0 Runtime (included in portable version)
- **WebView2**: Microsoft Edge WebView2 Runtime (auto-installed)

## 🚀 Installation

### Option 1: Portable Version (Recommended)

1. Download `SmartBrowserAI-win-x64-portable.zip`
2. Extract to your preferred location
3. Run `SmartBrowserAI.exe`
4. No installation required!

### Option 2: Build from Source

```bash
# Clone the repository
git clone https://github.com/yourusername/SmartBrowserAI.git
cd SmartBrowserAI

# Restore dependencies
dotnet restore

# Build the project
dotnet build --configuration Release

# Run the application
dotnet run
```

### Option 3: Publish Portable Version

```bash
# Publish as portable executable
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -p:PublishReadyToRun=true

# Output will be in: bin/Release/net8.0-windows/win-x64/publish/
```

## 🎮 Usage

### Basic Navigation

1. **Select an Engine**: Click any AI engine from the sidebar
2. **Search**: Use the search box to find specific engines
3. **Filter by Category**: Use the dropdown to filter by category
4. **Toggle Sidebar**: Click the hamburger menu to collapse/expand

### Keyboard Shortcuts

- `Ctrl + F`: Focus search box
- `Ctrl + Tab`: Next engine
- `Ctrl + Shift + Tab`: Previous engine
- `Esc`: Clear search

### Floating Toggle Window

- Always-on-top quick access button
- Click to show/hide main window
- Drag to reposition
- Perfect for multitasking

## 🏗️ Architecture

### Technology Stack

- **Framework**: .NET 8.0 + WPF
- **Browser Engine**: Microsoft Edge WebView2
- **UI Framework**: Material Design Themes
- **MVVM**: CommunityToolkit.MVVM
- **DI**: Microsoft.Extensions.DependencyInjection

### Project Structure

```
SmartBrowserAI/
├── Assets/              # Icons and resources
├── Controls/            # Custom WPF controls
├── Converters/          # Value converters
├── Helpers/             # Helper classes
├── Models/              # Data models
├── Services/            # Business logic services
├── Utils/               # Utility classes
├── ViewModels/          # MVVM view models
├── Views/               # WPF views
│   ├── UserControls/    # Reusable controls
│   └── Windows/         # Window views
├── App.xaml             # Application entry
├── MainWindow.xaml      # Main window
└── FloatingToggleWindow.xaml  # Floating button
```

## 🔧 Configuration

### Settings Location

Settings are stored in: `%APPDATA%/SmartBrowserAI/`

### Session Data

- **Sessions**: Automatic session persistence per engine
- **Cache**: Smart caching for faster loading
- **History**: Last selected engine restoration

## 🤝 Contributing

Contributions are welcome! Here's how you can help:

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/AmazingFeature`)
3. **Commit** your changes (`git commit -m 'Add some AmazingFeature'`)
4. **Push** to the branch (`git push origin feature/AmazingFeature`)
5. **Open** a Pull Request

### Development Guidelines

- Follow C# coding conventions
- Use meaningful commit messages
- Add comments for complex logic
- Test thoroughly before submitting

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- **Microsoft** - WebView2 and .NET Framework
- **Material Design** - UI components
- **AI Platforms** - All integrated AI engines
- **Open Source Community** - Various libraries and tools

## 📧 Contact & Support

- **Issues**: [GitHub Issues](https://github.com/yourusername/SmartBrowserAI/issues)
- **Discussions**: [GitHub Discussions](https://github.com/yourusername/SmartBrowserAI/discussions)
- **Email**: <your.email@example.com>

## 🗺️ Roadmap

- [ ] Multi-language support
- [ ] Custom engine addition
- [ ] Themes customization
- [ ] Keyboard shortcuts customization
- [ ] Export/Import settings
- [ ] Browser extensions support
- [ ] Cross-platform support (Linux, macOS)

## 📊 Stats

- **60+ AI Engines**: Comprehensive coverage
- **14 Categories**: Well-organized
- **Single Instance**: Resource efficient
- **Smart Sessions**: Automatic persistence
- **Modern UI**: Beautiful and intuitive

---

**Made with ❤️ for the AI community**

⭐ Star this repo if you find it useful!
