# Contributing to Smart Browser AI

Thank you for your interest in contributing to Smart Browser AI! This document provides guidelines and instructions for contributing.

## 🤝 How to Contribute

### Reporting Bugs
1. Check if the bug has already been reported in [Issues](https://github.com/yourusername/SmartBrowserAI/issues)
2. If not, create a new issue with:
   - Clear title and description
   - Steps to reproduce
   - Expected vs actual behavior
   - Screenshots if applicable
   - System information (OS, .NET version)

### Suggesting Features
1. Check existing [Issues](https://github.com/yourusername/SmartBrowserAI/issues) and [Discussions](https://github.com/yourusername/SmartBrowserAI/discussions)
2. Create a new discussion or issue with:
   - Clear description of the feature
   - Use cases and benefits
   - Possible implementation approach

### Code Contributions

#### Getting Started
1. Fork the repository
2. Clone your fork:
   ```bash
   git clone https://github.com/yourusername/SmartBrowserAI.git
   cd SmartBrowserAI
   ```
3. Create a feature branch:
   ```bash
   git checkout -b feature/your-feature-name
   ```

#### Development Setup
1. Install prerequisites:
   - Visual Studio 2022 or later
   - .NET 8.0 SDK
   - Git

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

#### Coding Standards
- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and concise
- Use async/await for I/O operations
- Handle exceptions appropriately

#### Code Style
```csharp
// Good example
public async Task<bool> LoadEngineAsync(AIEngine engine)
{
    if (engine == null)
        throw new ArgumentNullException(nameof(engine));

    try
    {
        await _sessionManager.SwitchEngineAsync(engine);
        return true;
    }
    catch (Exception ex)
    {
        _loggingService.LogError($"Failed to load engine: {ex.Message}");
        return false;
    }
}
```

#### Commit Messages
Use clear, descriptive commit messages:
- `feat: Add new AI engine category filter`
- `fix: Resolve memory leak in session manager`
- `docs: Update README with installation instructions`
- `refactor: Simplify engine loading logic`
- `test: Add unit tests for session persistence`

#### Pull Request Process
1. Update documentation if needed
2. Add tests for new features
3. Ensure all tests pass
4. Update CHANGELOG.md
5. Create a pull request with:
   - Clear title and description
   - Reference related issues
   - Screenshots for UI changes
   - Test results

### Adding New AI Engines
To add a new AI engine:

1. Open `MainWindow.xaml.cs`
2. Add to `InitializeEngines()` method:
```csharp
new AIEngine 
{ 
    Id = "unique-id", 
    Name = "Engine Name", 
    Description = "Brief description", 
    Url = "https://example.com", 
    IconPath = "🤖", 
    Category = EngineCategory.ConversationalAI 
}
```

3. Test the engine loads correctly
4. Submit a pull request

### Testing
- Test on Windows 10 and 11
- Verify all features work as expected
- Check for memory leaks
- Test with different screen resolutions
- Verify accessibility features

## 📋 Code Review Process
1. Maintainers will review your PR
2. Address any feedback or requested changes
3. Once approved, your PR will be merged
4. Your contribution will be credited

## 🎯 Priority Areas
We're especially interested in contributions for:
- Performance optimizations
- New AI engine integrations
- UI/UX improvements
- Bug fixes
- Documentation improvements
- Test coverage
- Accessibility enhancements

## 💬 Communication
- **GitHub Issues**: Bug reports and feature requests
- **GitHub Discussions**: General questions and ideas
- **Pull Requests**: Code contributions

## 📜 Code of Conduct
- Be respectful and inclusive
- Provide constructive feedback
- Focus on the code, not the person
- Help others learn and grow

## 🙏 Recognition
Contributors will be:
- Listed in CONTRIBUTORS.md
- Mentioned in release notes
- Credited in the application (for significant contributions)

## ❓ Questions?
Feel free to ask questions in:
- [GitHub Discussions](https://github.com/yourusername/SmartBrowserAI/discussions)
- [GitHub Issues](https://github.com/yourusername/SmartBrowserAI/issues)

Thank you for contributing to Smart Browser AI! 🚀
