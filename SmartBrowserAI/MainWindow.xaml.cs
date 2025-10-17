using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using SmartBrowserAI.Models;
using SmartBrowserAI.Services;
using SmartBrowserAI.Helpers;
using System;
using System.Threading.Tasks;

namespace SmartBrowserAI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private List<AIEngine> _allEngines = new();
    private List<AIEngine> _filteredEngines = new();
    private AIEngine? _selectedEngine;
    private bool _isSidebarVisible = true;
    private bool _isWebViewInitialized = false;
    private string _currentCategoryFilter = "All";

    // Smart Session Management
    private ISmartWebViewManager? _sessionManager;
    private ILoggingService? _loggingService;
    private ISessionPersistenceService? _persistenceService;
    private ISettingsService? _settingsService;
    private Controls.VisualFeedbackManager? _visualFeedbackManager;

    public MainWindow()
    {
        try
        {
            InitializeComponent();

            // Initialize services
            InitializeServices();

            InitializeEngines();
            InitializeCategoryFilter();
            PopulateEnginesList();

            // Set default search box text
            SearchBox.Foreground = new SolidColorBrush(Colors.Gray);

            // Restore last selected engine from settings
            RestoreLastSelectedEngine();

            // Initialize sidebar state
            MinimizeIndicator.Visibility = _isSidebarVisible ? Visibility.Collapsed : Visibility.Visible;

            // Initialize WebView after everything else is set up
            Loaded += MainWindow_Loaded;

            // Prevent window from being closed, hide instead
            Closing += MainWindow_Closing;

            // Auto-save on window state changes
            StateChanged += MainWindow_StateChanged;
            Deactivated += MainWindow_Deactivated;


        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error initializing application: {ex.Message}", "Error",
                          MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void InitializeServices()
    {
        // Initialize logging service
        _loggingService = new LoggingService();

        // Initialize settings service
        _settingsService = new SettingsService(_loggingService);

        // Initialize persistence service
        _persistenceService = new SessionPersistenceService(_loggingService);

        // Initialize session manager
        _sessionManager = new SmartWebViewManager(_loggingService, _persistenceService);

        // Subscribe to session manager events
        if (_sessionManager != null)
        {
            _sessionManager.EngineSwitchStarted += OnEngineSwitchStarted;
            _sessionManager.EngineSwitchCompleted += OnEngineSwitchCompleted;
            _sessionManager.SessionStateChanged += OnSessionStateChanged;
            _sessionManager.MemoryCleanupPerformed += OnMemoryCleanupPerformed;
        }

        _loggingService?.LogInfo("Services initialized successfully");
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await InitializeWebViewAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"WebView initialization error: {ex.Message}\n\nThe application will continue without WebView.",
                          "WebView Error", MessageBoxButton.OK, MessageBoxImage.Warning);

            // Hide WebView and show a fallback message
            WebViewControl.Visibility = Visibility.Collapsed;
            ModernLoadingIndicator.Visibility = Visibility.Visible;
        }
    }

    private void InitializeEngines()
    {
        _allEngines = new List<AIEngine>
        {
            // ✅ AI CHAT PLATFORMS - Interactive AI Conversations (14 websites)
            new AIEngine { Id = "chatgpt", Name = "ChatGPT", Description = "OpenAI's flagship conversational AI with GPT-4o", Url = "https://chatgpt.com", IconPath = "💬", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "claude", Name = "Claude", Description = "Anthropic's polite and contextual AI assistant", Url = "https://claude.ai", IconPath = "🧠", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "gemini", Name = "Google Gemini", Description = "Google's advanced multimodal AI model", Url = "https://gemini.google.com", IconPath = "✨", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "copilot", Name = "Microsoft Copilot", Description = "Microsoft's AI assistant integrated with Office 365", Url = "https://copilot.microsoft.com", IconPath = "🤖", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "perplexity", Name = "Perplexity", Description = "AI search engine with sourced answers", Url = "https://www.perplexity.ai", IconPath = "🔍", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "deepseek", Name = "DeepSeek", Description = "Research-focused AI for deep topic exploration", Url = "https://chat.deepseek.com", IconPath = "🔬", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "grok", Name = "Grok", Description = "xAI's conversational AI with real-time data", Url = "https://x.ai/grok", IconPath = "⚡", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "pi", Name = "Pi (Personal Intelligence)", Description = "Inflection AI's personal assistant", Url = "https://pi.ai", IconPath = "🤖", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "poe", Name = "Poe", Description = "Multi-model AI platform by Quora", Url = "https://poe.com", IconPath = "🤖", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "character", Name = "Character.AI", Description = "AI character conversations and roleplay", Url = "https://character.ai", IconPath = "🎭", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "you", Name = "You.com", Description = "AI search and chat platform", Url = "https://you.com", IconPath = "🔍", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "lechat-mistral", Name = "Le Chat (Mistral AI)", Description = "Privacy-focused AI chatbot with minimal data collection", Url = "https://chat.mistral.ai", IconPath = "🔒", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "quen-ai", Name = "Quen", Description = "Advanced AI assistant with multimodal capabilities", Url = "https://tongyi.aliyun.com", IconPath = "🧠", Category = EngineCategory.ConversationalAI },
            new AIEngine { Id = "chat-z-ai", Name = "Chat Z.AI", Description = "Interactive AI chat platform with advanced reasoning", Url = "https://www.z.ai", IconPath = "💬", Category = EngineCategory.ConversationalAI },

            // ✅ SEARCH ENGINES - Interactive Search Functionality (6 websites)
            new AIEngine { Id = "google", Name = "Google", Description = "World's most popular search engine", Url = "https://www.google.com", IconPath = "🔍", Category = EngineCategory.PrivacySearch },
            new AIEngine { Id = "startpage", Name = "Startpage", Description = "Anonymous Google Results", Url = "https://www.startpage.com", IconPath = "🔒", Category = EngineCategory.PrivacySearch },
            new AIEngine { Id = "brave", Name = "Brave Search", Description = "Private/Anonymous Search Engine", Url = "https://search.brave.com", IconPath = "🦁", Category = EngineCategory.PrivacySearch },
            new AIEngine { Id = "qwant", Name = "Qwant", Description = "European Privacy-focused Search", Url = "https://www.qwant.com", IconPath = "🇪🇺", Category = EngineCategory.PrivacySearch },
            new AIEngine { Id = "swisscows", Name = "Swisscows", Description = "Family-friendly, Privacy Search", Url = "https://swisscows.com", IconPath = "🐄", Category = EngineCategory.PrivacySearch },
            new AIEngine { Id = "mojeek", Name = "Mojeek", Description = "Independent Private Search Engine", Url = "https://www.mojeek.com", IconPath = "🔍", Category = EngineCategory.PrivacySearch },

            // ✅ AI TOOLS/APPLICATIONS - Direct-use AI Applications (23 websites)
            new AIEngine { Id = "dalle", Name = "DALL-E", Description = "OpenAI's image generator", Url = "https://labs.openai.com", IconPath = "🖼️", Category = EngineCategory.AIArtGeneration },
            new AIEngine { Id = "deepl", Name = "DeepL", Description = "Translation & Writing Aid", Url = "https://www.deepl.com/translator", IconPath = "🌐", Category = EngineCategory.TranslationWriting },
            new AIEngine { Id = "quillbot", Name = "QuillBot", Description = "Paraphrasing & Writing", Url = "https://quillbot.com", IconPath = "✍️", Category = EngineCategory.ParaphrasingWriting },
            new AIEngine { Id = "grammarly", Name = "Grammarly", Description = "Writing Enhancement", Url = "https://app.grammarly.com", IconPath = "📝", Category = EngineCategory.WritingEnhancement },
            new AIEngine { Id = "canva", Name = "Canva", Description = "AI-powered Design", Url = "https://www.canva.com", IconPath = "🎨", Category = EngineCategory.DesignCreativity },
            new AIEngine { Id = "removebg", Name = "Remove.bg", Description = "Image Background Removal", Url = "https://www.remove.bg", IconPath = "🖼️", Category = EngineCategory.BackgroundRemoval },
            new AIEngine { Id = "capcut", Name = "CapCut", Description = "AI Video Editing", Url = "https://www.capcut.com", IconPath = "🎬", Category = EngineCategory.VideoEditing },
            new AIEngine { Id = "elevenlabs", Name = "ElevenLabs", Description = "Voice Generation", Url = "https://elevenlabs.io", IconPath = "🗣️", Category = EngineCategory.VoiceGeneration },
            new AIEngine { Id = "suno", Name = "Suno", Description = "AI Music Generation", Url = "https://app.suno.ai", IconPath = "🎵", Category = EngineCategory.MusicGeneration },
            new AIEngine { Id = "deepai", Name = "DeepAI", Description = "AI APIs / Image Generation", Url = "https://deepai.org", IconPath = "🔧", Category = EngineCategory.AIAPIs },
            new AIEngine { Id = "huggingface", Name = "Hugging Face", Description = "Open-source AI Models", Url = "https://huggingface.co", IconPath = "🤗", Category = EngineCategory.OpenSourceAI },
            new AIEngine { Id = "quizizz", Name = "Quizizz", Description = "AI-powered Learning", Url = "https://quizizz.com", IconPath = "📚", Category = EngineCategory.ResearchLearning },
            new AIEngine { Id = "mgx-dev", Name = "mgx.dev", Description = "Interactive AI development and code generation platform", Url = "https://mgx.dev", IconPath = "🔧", Category = EngineCategory.AIAPIs },

            // ✅ AI CODE GENERATORS - Interactive Code Generation Tools (3 websites)
            new AIEngine { Id = "v0-dev", Name = "v0.dev", Description = "AI-powered React component generator from Vercel", Url = "https://v0.dev", IconPath = "⚛️", Category = EngineCategory.AIAPIs },
            new AIEngine { Id = "bolt-new", Name = "Bolt.new", Description = "Full-stack web app generator by StackBlitz", Url = "https://bolt.new", IconPath = "⚡", Category = EngineCategory.AIAPIs },
            new AIEngine { Id = "replit-ai", Name = "Replit AI", Description = "Interactive AI development environment", Url = "https://replit.com", IconPath = "🤖", Category = EngineCategory.AIAPIs },

            // ✅ AI DESIGN-TO-CODE TOOLS - Convert Designs to Code (3 websites)
            new AIEngine { Id = "locofy-ai", Name = "Locofy.ai", Description = "Convert Figma designs to production-ready code", Url = "https://locofy.ai", IconPath = "🎨", Category = EngineCategory.DesignCreativity },
            new AIEngine { Id = "teleporthq", Name = "TeleportHQ", Description = "AI-powered design to code conversion", Url = "https://teleporthq.io", IconPath = "🚀", Category = EngineCategory.DesignCreativity },
            new AIEngine { Id = "builder-io", Name = "Builder.io", Description = "Visual development platform with AI code generation", Url = "https://builder.io", IconPath = "🏗️", Category = EngineCategory.DesignCreativity },

            // ✅ AI WEBSITE BUILDERS - Interactive AI Website Creation (3 websites)
            new AIEngine { Id = "framer-ai", Name = "Framer AI", Description = "AI-powered website builder with code export", Url = "https://framer.com", IconPath = "🖼️", Category = EngineCategory.DesignCreativity },
            new AIEngine { Id = "webflow-ai", Name = "Webflow", Description = "Visual web design platform with AI assistance", Url = "https://webflow.com", IconPath = "🌊", Category = EngineCategory.DesignCreativity },
            new AIEngine { Id = "durable-ai", Name = "Durable AI", Description = "30-second AI website builder for businesses", Url = "https://durable.co", IconPath = "⚡", Category = EngineCategory.DesignCreativity },

            // ✅ INTERACTIVE TOOLS - Online Tools and Demos (9 websites)
            new AIEngine { Id = "shodan", Name = "Shodan", Description = "Search engine for Internet-connected devices and services", Url = "https://www.shodan.io", IconPath = "🌐", Category = EngineCategory.OSINTTools },
            new AIEngine { Id = "pentest-tools", Name = "Pentest-Tools.com", Description = "Comprehensive online penetration testing platform with ML-enhanced vulnerability scanners", Url = "https://pentest-tools.com", IconPath = "🛡️", Category = EngineCategory.PenetrationTesting },
            new AIEngine { Id = "postman", Name = "Postman", Description = "API development and testing platform", Url = "https://www.postman.com", IconPath = "📮", Category = EngineCategory.APITesting },
            new AIEngine { Id = "notion", Name = "Notion", Description = "All-in-one workspace for notes, docs, and project management", Url = "https://www.notion.so", IconPath = "📝", Category = EngineCategory.ProductivityTools },
            new AIEngine { Id = "monday", Name = "Monday.com", Description = "Work management platform with workflow automation", Url = "https://monday.com", IconPath = "📅", Category = EngineCategory.ProductivityTools },
            new AIEngine { Id = "unsplash", Name = "Unsplash", Description = "High-quality free stock photography platform", Url = "https://unsplash.com", IconPath = "📸", Category = EngineCategory.DesignResources },
            new AIEngine { Id = "archive-org", Name = "Archive.org (Wayback Machine)", Description = "Digital library and internet archive", Url = "https://archive.org", IconPath = "📚", Category = EngineCategory.ResearchTools },
            new AIEngine { Id = "haveibeenpwned", Name = "Have I Been Pwned", Description = "Data breach notification and password security service", Url = "https://haveibeenpwned.com", IconPath = "🔓", Category = EngineCategory.SecurityTools },
            new AIEngine { Id = "apidog", Name = "Apidog", Description = "All-in-one API development and testing platform", Url = "https://apidog.com", IconPath = "🐕", Category = EngineCategory.APITesting }
        };
    }

    private void InitializeCategoryFilter()
    {
        // Clear existing items
        ModernCategoryFilter.Items.Clear();

        // Add "All Categories" first
        var allItem = new ComboBoxItem
        {
            Content = CreateDropdownItem("🌟", "All Categories", _allEngines.Count),
            Tag = "All"
        };
        ModernCategoryFilter.Items.Add(allItem);

        // Get used categories and create dropdown items
        var usedCategories = _allEngines
            .Select(e => e.Category)
            .Distinct()
            .OrderBy(c => CategoryHelper.GetCategoryDisplayName(c));

        foreach (var category in usedCategories)
        {
            var count = _allEngines.Count(e => e.Category == category);
            var icon = GetCategoryIcon(category.ToString());
            var displayName = CategoryHelper.GetCategoryDisplayName(category);

            var item = new ComboBoxItem
            {
                Content = CreateDropdownItem(icon, displayName, count),
                Tag = category.ToString()
            };
            ModernCategoryFilter.Items.Add(item);
        }

        ModernCategoryFilter.SelectedIndex = 0;
        UpdateCategoryDisplay("All", "All Categories", _allEngines.Count);
    }

    private StackPanel CreateDropdownItem(string icon, string text, int count)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal };

        // Icon for dropdown items
        var iconBlock = new TextBlock
        {
            Text = icon,
            FontSize = 14,
            Margin = new Thickness(0, 0, 8, 0),
            VerticalAlignment = VerticalAlignment.Center
        };

        // Text
        var textBlock = new TextBlock
        {
            Text = text,
            FontSize = 12,
            FontWeight = FontWeights.Medium,
            VerticalAlignment = VerticalAlignment.Center
        };

        panel.Children.Add(iconBlock);
        panel.Children.Add(textBlock);

        return panel;
    }

    private void UpdateCategoryDisplay(string categoryKey, string displayName, int count)
    {
        // Update count badge
        CategoryCountText.Text = count.ToString();

        // Update badge color based on category
        var (bgColor, _) = GetPillColors(categoryKey);
        CategoryCountBadge.Background = new SolidColorBrush(bgColor);
    }

    // Pills methods removed - now using modern dropdown

    private string GetCategoryIcon(string categoryKey)
    {
        return categoryKey switch
        {
            "All" => "🌟",
            "ConversationalAI" => "💬",
            "PrivacySearch" => "🔒",
            "AIArtGeneration" => "🎨",
            "TranslationWriting" => "✍️",
            "DesignCreativity" => "🎭",
            "ProductivityAssistant" => "⚡",
            "ResearchLearning" => "📚",
            "VideoEditing" => "🎬",
            "VoiceGeneration" => "🎤",
            "WorkflowAutomation" => "🔄",
            "ImageProcessing" => "🖼️",
            "MusicGeneration" => "🎵",
            "OpenSourceAI" => "🔓",
            "MultiModelChat" => "🤖",
            "BackgroundRemoval" => "✂️",
            "ParaphrasingWriting" => "📝",
            "WritingEnhancement" => "✨",
            "AIPersonalities" => "👥",
            "AIAPIs" => "🔌",
            "ConversationalSearch" => "🔍",

            // NEW CATEGORIES - 2024/2025 Expansion Icons
            "PenetrationTesting" => "🛡️",
            "OSINTTools" => "🕵️",
            "PrivacyAI" => "🔐",
            "PrivacyTools" => "🔒",
            "APITesting" => "🧪",
            "DeveloperTools" => "👨‍💻",
            "DesignTools" => "🎨",
            "ProductivityTools" => "📊",
            "DesignResources" => "🖼️",
            "ResearchTools" => "🔬",
            "SecurityTools" => "🛡️",
            _ => "🏷️"
        };
    }

    private void UpdatePillAppearance(Button pill, bool isSelected)
    {
        if (isSelected)
        {
            // Selected state - vibrant colors
            var categoryKey = pill.Tag.ToString();
            var (bgColor, shadowColor) = GetPillColors(categoryKey);

            pill.Background = new SolidColorBrush(bgColor);
            pill.BorderBrush = new SolidColorBrush(bgColor);
            pill.Foreground = Brushes.White;

            // Glowing effect
            pill.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = shadowColor,
                Direction = 270,
                ShadowDepth = 1,
                BlurRadius = 6,
                Opacity = 0.6
            };
        }
        else
        {
            // Unselected state - subtle with hint of color
            var categoryKey = pill.Tag.ToString();
            var (bgColor, _) = GetPillColors(categoryKey);

            // Very subtle background with color hint
            pill.Background = new SolidColorBrush(Color.FromRgb(55, 65, 81)); // Darker gray
            pill.BorderBrush = new SolidColorBrush(Color.FromArgb(80, bgColor.R, bgColor.G, bgColor.B)); // More visible color hint
            pill.Foreground = new SolidColorBrush(Color.FromRgb(203, 213, 225)); // Lighter gray for better readability
            pill.Effect = null;
        }

        // Apply simple rounded corners using resources
        try
        {
            ApplyPillStyle(pill);
        }
        catch
        {
            // Fallback: just set basic properties
            pill.BorderThickness = new Thickness(1);
            pill.Cursor = System.Windows.Input.Cursors.Hand;
        }
    }

    private (Color bgColor, Color shadowColor) GetPillColors(string categoryKey)
    {
        return categoryKey switch
        {
            "All" => (Color.FromRgb(124, 58, 237), Color.FromRgb(109, 40, 217)), // Vibrant Purple
            "ConversationalAI" => (Color.FromRgb(37, 99, 235), Color.FromRgb(29, 78, 216)), // Bright Blue
            "PrivacySearch" => (Color.FromRgb(22, 163, 74), Color.FromRgb(21, 128, 61)), // Vibrant Green
            "AIArtGeneration" => (Color.FromRgb(147, 51, 234), Color.FromRgb(126, 34, 206)), // Rich Purple
            "TranslationWriting" => (Color.FromRgb(234, 88, 12), Color.FromRgb(194, 65, 12)), // Bright Orange
            "DesignCreativity" => (Color.FromRgb(219, 39, 119), Color.FromRgb(190, 24, 93)), // Hot Pink
            "ProductivityAssistant" => (Color.FromRgb(13, 148, 136), Color.FromRgb(15, 118, 110)), // Teal
            "ResearchLearning" => (Color.FromRgb(124, 58, 237), Color.FromRgb(109, 40, 217)), // Violet
            "VideoEditing" => (Color.FromRgb(220, 38, 38), Color.FromRgb(185, 28, 28)), // Bright Red
            "VoiceGeneration" => (Color.FromRgb(217, 119, 6), Color.FromRgb(180, 83, 9)), // Amber
            "WorkflowAutomation" => (Color.FromRgb(8, 145, 178), Color.FromRgb(14, 116, 144)), // Cyan
            "ImageProcessing" => (Color.FromRgb(101, 163, 13), Color.FromRgb(77, 124, 15)), // Lime
            "MusicGeneration" => (Color.FromRgb(225, 29, 72), Color.FromRgb(190, 18, 60)), // Rose
            "OpenSourceAI" => (Color.FromRgb(5, 150, 105), Color.FromRgb(6, 120, 86)), // Emerald
            "MultiModelChat" => (Color.FromRgb(67, 56, 202), Color.FromRgb(55, 48, 163)), // Deep Indigo
            "BackgroundRemoval" => (Color.FromRgb(107, 114, 128), Color.FromRgb(75, 85, 99)), // Slate
            "ParaphrasingWriting" => (Color.FromRgb(245, 158, 11), Color.FromRgb(217, 119, 6)), // Yellow
            "WritingEnhancement" => (Color.FromRgb(16, 185, 129), Color.FromRgb(5, 150, 105)), // Emerald
            "AIPersonalities" => (Color.FromRgb(225, 29, 72), Color.FromRgb(190, 18, 60)), // Rose
            "AIAPIs" => (Color.FromRgb(71, 85, 105), Color.FromRgb(51, 65, 85)), // Dark Slate
            "ConversationalSearch" => (Color.FromRgb(8, 145, 178), Color.FromRgb(14, 116, 144)), // Cyan
            _ => (Color.FromRgb(107, 114, 128), Color.FromRgb(75, 85, 99)) // Default gray
        };
    }

    private void PopulateEnginesList()
    {
        EnginesList.Children.Clear();

        // Apply category filter
        _filteredEngines = _currentCategoryFilter == "All"
            ? _allEngines.ToList()
            : _allEngines.Where(e => e.Category.ToString() == _currentCategoryFilter).ToList();

        foreach (var engine in _filteredEngines)
        {
            var engineButton = CreateEngineButton(engine);
            EnginesList.Children.Add(engineButton);
        }

        // Update selection after populating
        UpdateEngineSelection();
    }

    private ControlTemplate CreatePillTemplate()
    {
        var template = new ControlTemplate(typeof(Button));

        // Create border element
        var borderFactory = new FrameworkElementFactory(typeof(Border));
        borderFactory.SetBinding(Border.BackgroundProperty, new Binding("Background") { RelativeSource = RelativeSource.TemplatedParent });
        borderFactory.SetBinding(Border.BorderBrushProperty, new Binding("BorderBrush") { RelativeSource = RelativeSource.TemplatedParent });
        borderFactory.SetBinding(Border.BorderThicknessProperty, new Binding("BorderThickness") { RelativeSource = RelativeSource.TemplatedParent });
        borderFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(12));
        borderFactory.SetValue(Border.PaddingProperty, new Thickness(0));

        // Create content presenter
        var contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
        contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        contentFactory.SetBinding(ContentPresenter.ContentProperty, new Binding("Content") { RelativeSource = RelativeSource.TemplatedParent });

        borderFactory.AppendChild(contentFactory);
        template.VisualTree = borderFactory;

        // Add hover trigger
        var hoverTrigger = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
        hoverTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.9));
        template.Triggers.Add(hoverTrigger);

        // Add press trigger
        var pressTrigger = new Trigger { Property = Button.IsPressedProperty, Value = true };
        pressTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.7));
        template.Triggers.Add(pressTrigger);

        return template;
    }

    private void ApplyPillStyle(Button pill)
    {
        // Create rounded pill style
        var style = new Style(typeof(Button));

        // Create template with more rounded corners
        var template = new ControlTemplate(typeof(Button));
        var border = new FrameworkElementFactory(typeof(Border));

        // Bind properties
        border.SetBinding(Border.BackgroundProperty, new Binding("Background") { RelativeSource = RelativeSource.TemplatedParent });
        border.SetBinding(Border.BorderBrushProperty, new Binding("BorderBrush") { RelativeSource = RelativeSource.TemplatedParent });
        border.SetBinding(Border.BorderThicknessProperty, new Binding("BorderThickness") { RelativeSource = RelativeSource.TemplatedParent });
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(12)); // Compact rounded

        // Add content presenter
        var content = new FrameworkElementFactory(typeof(ContentPresenter));
        content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);

        border.AppendChild(content);
        template.VisualTree = border;

        // Add hover and press triggers
        var hoverTrigger = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
        hoverTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.9));
        template.Triggers.Add(hoverTrigger);

        var pressTrigger = new Trigger { Property = Button.IsPressedProperty, Value = true };
        pressTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.7));
        template.Triggers.Add(pressTrigger);

        style.Setters.Add(new Setter(Button.TemplateProperty, template));
        style.Setters.Add(new Setter(Button.CursorProperty, System.Windows.Input.Cursors.Hand));

        pill.Style = style;
    }

    // CategoryPill_Click removed - now using modern dropdown

    private Border CreateEngineButton(AIEngine engine)
    {
        var border = new Border();

        // Apply the enhanced style
        border.Style = (Style)FindResource("EngineItemStyle");
        border.Background = (Brush)FindResource("BgTransparentBrush");

        var stackPanel = new StackPanel();

        var titlePanel = new StackPanel { Orientation = Orientation.Horizontal };

        var iconText = new TextBlock
        {
            Text = engine.IconPath,
            FontSize = 18, // Increased from 16
            Margin = new Thickness(0, 0, 8, 0),
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A855F7")) // Purple color
        };

        var nameText = new TextBlock
        {
            Text = engine.Name,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f8fafc")),
            FontSize = 15,
            FontWeight = FontWeights.Medium
        };

        titlePanel.Children.Add(iconText);
        titlePanel.Children.Add(nameText);

        // Add category pill
        var categoryPill = new Border
        {
            Background = CategoryHelper.GetCategoryColor(engine.Category),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(6, 2, 6, 2),
            Margin = new Thickness(8, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };

        var categoryText = new TextBlock
        {
            Text = CategoryHelper.GetCategoryDisplayName(engine.Category),
            Foreground = Brushes.White,
            FontSize = 9,
            FontWeight = FontWeights.Medium
        };

        categoryPill.Child = categoryText;
        titlePanel.Children.Add(categoryPill);

        var descText = new TextBlock
        {
            Text = engine.Description,
            Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")),
            FontSize = 12,
            Margin = new Thickness(0, 4, 0, 0)
        };

        stackPanel.Children.Add(titlePanel);
        stackPanel.Children.Add(descText);
        border.Child = stackPanel;

        // Store reference for selection highlighting
        border.Tag = engine;

        // Add click event
        border.MouseLeftButtonUp += (s, e) => SelectEngine(engine);

        // Enhanced hover effects with aurora gradient
        border.MouseEnter += (s, e) =>
        {
            if (!IsSelectedEngine(engine))
            {
                var auroraGradient = (LinearGradientBrush)FindResource("AuroraHoverBrush");
                border.Background = auroraGradient;

                // Add glow effect
                border.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Colors.Purple,
                    BlurRadius = 15,
                    ShadowDepth = 0,
                    Opacity = 0.6
                };
            }
        };

        border.MouseLeave += (s, e) =>
        {
            if (!IsSelectedEngine(engine))
            {
                border.Background = (Brush)FindResource("BgTransparentBrush");
                border.Effect = null;
            }
        };

        return border;
    }

    private bool IsSelectedEngine(AIEngine engine)
    {
        return _selectedEngine != null && _selectedEngine.Id == engine.Id;
    }

    private void UpdateEngineSelection()
    {
        // Update all engine buttons to reflect selection
        foreach (Border border in EnginesList.Children.OfType<Border>())
        {
            if (border.Tag is AIEngine engine)
            {
                var stackPanel = border.Child as StackPanel;
                var titlePanel = stackPanel?.Children[0] as StackPanel;
                var iconText = titlePanel?.Children[0] as TextBlock;
                var nameText = titlePanel?.Children[1] as TextBlock;
                var descText = stackPanel?.Children[1] as TextBlock;

                if (IsSelectedEngine(engine))
                {
                    // Selected state - enhanced visibility
                    if (iconText != null)
                    {
                        iconText.FontSize = 24; // Even larger for selected
                        iconText.Foreground = new SolidColorBrush(Colors.White); // White for contrast
                    }

                    if (nameText != null)
                    {
                        nameText.Foreground = new SolidColorBrush(Colors.White); // White text
                        nameText.FontWeight = FontWeights.Bold; // Bold for emphasis
                        nameText.FontSize = 16; // Larger font
                        nameText.Margin = new Thickness(0, 2, 0, 0); // Add top margin for better spacing
                    }

                    if (descText != null)
                    {
                        descText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E2E8F0")); // Light gray
                        descText.FontSize = 13; // Slightly larger
                    }

                    border.Background = (LinearGradientBrush)FindResource("AuroraGradientBrush");
                    border.Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = Colors.Cyan,
                        BlurRadius = 15,
                        ShadowDepth = 0,
                        Opacity = 0.6
                    };
                }
                else
                {
                    // Normal state
                    if (iconText != null)
                    {
                        iconText.FontSize = 18; // Normal size
                        iconText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A855F7")); // Purple
                    }

                    if (nameText != null)
                    {
                        nameText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f8fafc")); // Normal white
                        nameText.FontWeight = FontWeights.Medium; // Normal weight
                        nameText.FontSize = 15; // Normal size
                    }

                    if (descText != null)
                    {
                        descText.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#94a3b8")); // Normal gray
                        descText.FontSize = 12; // Normal size
                    }

                    border.Background = (Brush)FindResource("BgTransparentBrush");
                    border.Effect = null;
                }
            }
        }
    }

    private async void SelectEngine(AIEngine engine)
    {
        _selectedEngine = engine;
        UpdateCurrentEngineDisplay();
        UpdateEngineSelection();

        // Save selected engine to settings for auto-restore
        await SaveSelectedEngineToSettings(engine.Id);

        // Use session manager if available, otherwise fallback to old method
        if (_sessionManager != null && _isWebViewInitialized)
        {
            await LoadEngineWithSessionManagerAsync(engine);
        }
        else
        {
            LoadEngineInWebView();
        }
    }

    private void UpdateCurrentEngineDisplay()
    {
        // Update modern loading indicator with engine info
        if (_selectedEngine != null)
        {
            ModernLoadingIndicator.SetEngineInfo(_selectedEngine.Name, _selectedEngine.Url);
        }
    }

    private async Task InitializeWebViewAsync()
    {
        try
        {
            // Create WebView2 environment with caching enabled
            var userDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartBrowserAI", "WebView2Cache");
            Directory.CreateDirectory(userDataFolder);

            // Prefer Fixed Version WebView2 runtime next to the app for portability
            var exeDir = AppContext.BaseDirectory;
            string? browserExecutableFolder = null;
            var fixed1 = Path.Combine(exeDir, "WebView2Runtime");
            var fixed2 = Path.Combine(exeDir, "Assets", "WebView2Runtime");
            if (Directory.Exists(fixed1)) browserExecutableFolder = fixed1;
            else if (Directory.Exists(fixed2)) browserExecutableFolder = fixed2;

            var environment = await CoreWebView2Environment.CreateAsync(browserExecutableFolder, userDataFolder);
            await WebViewControl.EnsureCoreWebView2Async(environment);

            // Configure WebView2 settings for optimal performance
            ConfigureWebViewSettings();

            // Initialize Visual Feedback Manager
            _visualFeedbackManager = new Controls.VisualFeedbackManager(
                ModernLoadingIndicator,
                WebViewTransitionContainer,
                StatusText,
                this
            );

            // Initialize Smart Session Manager
            if (_sessionManager != null)
            {
                // Use optimized settings for better switching performance
                var cacheSettings = new SessionCacheSettings
                {
                    MaxCachedSessions = 8, // More cached sessions for faster switching
                    MaxSessionAgeMinutes = 45, // Keep sessions longer
                    AutoSaveToDisk = true,
                    EnablePreloading = true,
                    PreloadCount = 4, // Preload more engines
                    CleanupIntervalMinutes = 15, // Less frequent cleanup
                    CompressSessionData = false, // Disable compression for speed
                    EnableSessionRestore = true
                };

                await _sessionManager.InitializeAsync(WebViewControl, cacheSettings);

                // Show preloading feedback
                if (_visualFeedbackManager != null)
                {
                    var topEngines = _allEngines.Take(5).ToList();
                    await _visualFeedbackManager.ShowPreloadingAsync(topEngines);
                }

                // Preload top engines immediately
                await _sessionManager.PreloadEnginesAsync(_allEngines.Take(5));
            }

            _isWebViewInitialized = true;

            // Load initial engine using session manager
            if (_selectedEngine != null)
            {
                await LoadEngineWithSessionManagerAsync(_selectedEngine);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Failed to initialize WebView: {ex.Message}");
        }
    }

    private void ConfigureWebViewSettings()
    {
        if (WebViewControl.CoreWebView2 == null) return;

        var settings = WebViewControl.CoreWebView2.Settings;

        // Enable caching and performance optimizations
        settings.IsGeneralAutofillEnabled = true;
        settings.IsPasswordAutosaveEnabled = true;
        settings.AreDevToolsEnabled = false; // Disable for production
        settings.AreDefaultScriptDialogsEnabled = true;
        settings.AreHostObjectsAllowed = false;
        settings.IsScriptEnabled = true;
        settings.IsWebMessageEnabled = false;
        settings.IsStatusBarEnabled = false;
        settings.IsSwipeNavigationEnabled = true;
        settings.IsPinchZoomEnabled = true;

        // Add custom user agent for better compatibility
        settings.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 SmartBrowserAI/1.0";

        // Enable additional web features for better performance

        // Set cache headers for better performance
        WebViewControl.CoreWebView2.DOMContentLoaded += async (s, e) =>
        {
            try
            {
                // Inject performance optimizations
                await WebViewControl.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
                    // Preload critical resources
                    if ('serviceWorker' in navigator) {
                        navigator.serviceWorker.register('/sw.js').catch(() => {});
                    }

                    // Optimize images loading
                    document.addEventListener('DOMContentLoaded', function() {
                        const images = document.querySelectorAll('img[data-src]');
                        images.forEach(img => {
                            img.src = img.dataset.src;
                        });
                    });
                ");
            }
            catch
            {
                // Ignore script injection errors
            }
        };
    }



    private async void LoadEngineInWebView()
    {
        if (!_isWebViewInitialized || _selectedEngine == null) return;

        try
        {
            ShowLoading();

            // Log the URL being navigated to for debugging
            _loggingService?.LogInfo($"Navigating to {_selectedEngine.Name}: {_selectedEngine.Url}");

            // Clear any existing navigation and force navigate to correct URL
            if (WebViewControl.CoreWebView2 != null)
            {
                WebViewControl.CoreWebView2.Stop();
                await Task.Delay(100); // Small delay to ensure stop completes
                WebViewControl.CoreWebView2.Navigate(_selectedEngine.Url);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load {_selectedEngine.Name}: {ex.Message}");
            _loggingService?.LogError($"Navigation failed for {_selectedEngine.Name}", ex);
        }
    }

    private void ShowLoading()
    {
        ModernLoadingIndicator.Visibility = Visibility.Visible;
        ModernLoadingIndicator.IsLoading = true;

        // Update loading info if engine is selected
        if (_selectedEngine != null)
        {
            ModernLoadingIndicator.SetEngineInfo(_selectedEngine.Name, _selectedEngine.Url);
        }

        WebViewControl.Visibility = Visibility.Collapsed;
        ErrorIndicator.Visibility = Visibility.Collapsed;
        StatusText.Text = $"Loading {_selectedEngine?.Name ?? "AI Engine"}...";
    }

    private void ShowWebView()
    {
        ModernLoadingIndicator.IsLoading = false;
        ModernLoadingIndicator.Visibility = Visibility.Collapsed;
        WebViewControl.Visibility = Visibility.Visible;
        ErrorIndicator.Visibility = Visibility.Collapsed;
        StatusText.Text = $"🔥 𝓂𝒶𝓈 𝓅𝓊𝓉𝓇𝒶 🧠 @[Engine AI] ✨ @[Claude] with ❤️ 🔥";
    }

    private void HideLoading()
    {
        ShowWebView();
    }

    private void ShowError(string message)
    {
        ModernLoadingIndicator.IsLoading = false;
        ModernLoadingIndicator.Visibility = Visibility.Collapsed;
        WebViewControl.Visibility = Visibility.Collapsed;
        ErrorIndicator.Visibility = Visibility.Visible;
        ErrorMessageText.Text = message;
        StatusText.Text = "Error loading AI engine";
    }

    private void LaunchButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = _selectedEngine.Url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error opening browser: {ex.Message}", "Error",
                          MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (SearchBox.Text == "Search engines...")
        {
            SearchBox.Text = "";
            SearchBox.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#f8fafc"));
        }
    }

    private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            SearchBox.Text = "Search engines...";
            SearchBox.Foreground = new SolidColorBrush(Colors.Gray);
        }
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (SearchBox.Text == "Search engines..." || SearchBox.Foreground.ToString() == Colors.Gray.ToString())
            return;

        var searchText = SearchBox.Text.ToLower();
        var filteredEngines = _allEngines.Where(engine =>
            engine.Name.ToLower().Contains(searchText) ||
            engine.Description.ToLower().Contains(searchText)).ToList();

        EnginesList.Children.Clear();
        foreach (var engine in filteredEngines)
        {
            var engineButton = CreateEngineButton(engine);
            EnginesList.Children.Add(engineButton);
        }
    }

    // Sidebar Toggle Methods
    private void HamburgerButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleSidebar();
    }

    private void ToggleSidebar()
    {
        _isSidebarVisible = !_isSidebarVisible;

        var storyboard = new Storyboard();
        var animation = new DoubleAnimation
        {
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
            From = SidebarTransform.X
        };

        if (_isSidebarVisible)
        {
            // Show sidebar
            animation.To = 0;
            SidebarColumn.Width = new GridLength(340);
            SidebarGrid.Visibility = Visibility.Visible;
            MinimizeIndicator.Visibility = Visibility.Collapsed;
        }
        else
        {
            // Hide sidebar
            animation.To = -340;
            // Don't set width to 0, just hide visually
            animation.Completed += (s, e) =>
            {
                if (!_isSidebarVisible)
                {
                    SidebarColumn.Width = new GridLength(0);
                    MinimizeIndicator.Visibility = Visibility.Visible;
                }
            };
        }

        Storyboard.SetTarget(animation, SidebarTransform);
        Storyboard.SetTargetProperty(animation, new PropertyPath("X"));
        storyboard.Children.Add(animation);
        storyboard.Begin();
    }

    // WebView Event Handlers
    private void WebView_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
    {
        ShowLoading();
    }

    private void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        if (e.IsSuccess)
        {
            ShowWebView();
        }
        else
        {
            ShowError("Navigation failed");
        }
    }

    private void WebView_CoreWebView2InitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
    {
        if (e.IsSuccess)
        {
            _isWebViewInitialized = true;
            LoadEngineInWebView();
        }
        else
        {
            ShowError($"WebView initialization failed: {e.InitializationException?.Message}");
        }
    }

    // Additional Button Handlers
    private void RetryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedEngine != null)
        {
            LoadEngineInWebView();
        }
    }

    private void MinimizeIndicator_Click(object sender, RoutedEventArgs e)
    {
        // Show sidebar when minimize indicator is clicked
        if (!_isSidebarVisible)
        {
            ToggleSidebar();
        }
    }

    private void ModernCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ModernCategoryFilter.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag != null)
        {
            var categoryKey = selectedItem.Tag.ToString() ?? "All";
            _currentCategoryFilter = categoryKey;

            // Update display
            var count = categoryKey == "All"
                ? _allEngines.Count
                : _allEngines.Count(eng => eng.Category.ToString() == categoryKey);

            var displayName = categoryKey == "All"
                ? "All Categories"
                : CategoryHelper.GetCategoryDisplayName(Enum.Parse<EngineCategory>(categoryKey));

            UpdateCategoryDisplay(categoryKey, displayName, count);

            // Refresh engines list
            PopulateEnginesList();

            // Add smooth animation
            var storyboard = new Storyboard();
            var fadeOut = new DoubleAnimation(1.0, 0.7, TimeSpan.FromMilliseconds(150));
            var fadeIn = new DoubleAnimation(0.7, 1.0, TimeSpan.FromMilliseconds(150));
            fadeIn.BeginTime = TimeSpan.FromMilliseconds(150);

            Storyboard.SetTarget(fadeOut, EnginesList);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath(UIElement.OpacityProperty));
            Storyboard.SetTarget(fadeIn, EnginesList);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath(UIElement.OpacityProperty));

            storyboard.Children.Add(fadeOut);
            storyboard.Children.Add(fadeIn);
            storyboard.Begin();
        }
    }

    // Event handlers removed - no longer needed since main icon is removed

    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        // Show confirmation dialog
        var result = MessageBox.Show("Are you sure you want to exit Smart Browser AI?",
                                   "Exit Application",
                                   MessageBoxButton.YesNo,
                                   MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            Application.Current.Shutdown();
        }
    }

    private async void RestoreLastSelectedEngine()
    {
        try
        {
            // Load settings to get last selected engine
            var settings = await _settingsService.LoadSettingsAsync();
            var lastSelectedEngineId = settings.SelectedEngineId;

            // Find the engine by ID
            var lastSelectedEngine = _allEngines?.FirstOrDefault(e => e.Id == lastSelectedEngineId);

            if (lastSelectedEngine != null)
            {
                _selectedEngine = lastSelectedEngine;
                _loggingService?.LogInfo($"Restored last selected engine: {lastSelectedEngine.Name}");
            }
            else
            {
                // Fallback to default engine (ChatGPT is first in the list)
                _selectedEngine = _allEngines?.FirstOrDefault() ?? new AIEngine { Name = "ChatGPT", IconPath = "💬", Url = "https://chatgpt.com" };
                _loggingService?.LogInfo($"Last selected engine not found, using default: {_selectedEngine.Name}");
            }

            UpdateCurrentEngineDisplay();
            UpdateEngineSelection();
        }
        catch (Exception ex)
        {
            _loggingService?.LogError("Failed to restore last selected engine", ex);
            // Fallback to default engine
            _selectedEngine = _allEngines?.FirstOrDefault() ?? new AIEngine { Name = "ChatGPT", IconPath = "💬", Url = "https://chatgpt.com" };
            UpdateCurrentEngineDisplay();
        }
    }

    private async Task SaveSelectedEngineToSettings(string engineId)
    {
        try
        {
            var settings = await _settingsService.LoadSettingsAsync();
            settings.SelectedEngineId = engineId;
            await _settingsService.SaveSettingsAsync(settings);
            _loggingService?.LogInfo($"Saved selected engine to settings: {engineId}");
        }
        catch (Exception ex)
        {
            _loggingService?.LogError($"Failed to save selected engine to settings: {engineId}", ex);
        }
    }

    private async Task ClearEngineSessionAsync(string engineId)
    {
        try
        {
            if (_sessionManager != null)
            {
                // Clear cached session for this engine to prevent URL conflicts
                _sessionManager.ClearSessionState(engineId);
                _loggingService?.LogInfo($"Cleared session cache for engine: {engineId}");
            }
        }
        catch (Exception ex)
        {
            _loggingService?.LogError($"Failed to clear session for engine {engineId}", ex);
        }
    }

    private async Task LoadEngineWithSessionManagerAsync(AIEngine engine)
    {
        if (_sessionManager == null) return;

        try
        {
            // Show loading immediately for better UX
            ShowLoading();

            // Force create new session instead of using cached one
            var success = await _sessionManager.SwitchToEngineAsync(engine);

            // Preload next likely engines while switching
            _ = Task.Run(async () =>
            {
                try
                {
                    var nextEngines = GetNextLikelyEngines(engine);
                    await _sessionManager.PreloadEnginesAsync(nextEngines);
                }
                catch (Exception ex)
                {
                    _loggingService?.LogError("Failed to preload engines", ex);
                }
            });

            if (!success)
            {
                // Fallback to traditional loading with correct URL
                LoadEngineInWebView();
            }
        }
        catch (Exception ex)
        {
            _loggingService?.LogError($"Failed to load engine with session manager: {engine.Name}", ex);
            ShowError($"Failed to load {engine.Name}: {ex.Message}");
        }
    }

    private IEnumerable<AIEngine> GetNextLikelyEngines(AIEngine currentEngine)
    {
        // Get engines from same category or popular ones
        var sameCategory = _allEngines
            .Where(e => e.Category == currentEngine.Category && e.Id != currentEngine.Id)
            .Take(2);

        var popular = _allEngines
            .Where(e => e.Id != currentEngine.Id && !sameCategory.Contains(e))
            .Take(1);

        return sameCategory.Concat(popular);
    }

    // Session Manager Event Handlers
    private void OnEngineSwitchStarted(object? sender, AIEngine engine)
    {
        // UI updates on UI thread for immediate response
        Dispatcher.BeginInvoke(async () =>
        {
            if (_visualFeedbackManager != null)
            {
                await _visualFeedbackManager.ShowEngineSwitchingAsync(_selectedEngine, engine);
            }
            else
            {
                // Fallback to basic loading
                ShowLoading();
            }
        });
        _loggingService?.LogInfo($"Engine switch started: {engine.Name}");
    }

    private void OnEngineSwitchCompleted(object? sender, AIEngine engine)
    {
        // UI updates on UI thread for immediate response
        Dispatcher.BeginInvoke(async () =>
        {
            if (_visualFeedbackManager != null)
            {
                await _visualFeedbackManager.ShowConnectionSuccessAsync(engine);

                // Hide loading after success animation
                await Task.Delay(1000);
                HideLoading();
            }
            else
            {
                // Fallback to basic success
                ModernLoadingIndicator.ShowSuccess($"Connected to {engine.Name}");
                await Task.Delay(800);
                HideLoading();
            }
        });
        _loggingService?.LogInfo($"Engine switch completed: {engine.Name}");
    }

    private void OnSessionStateChanged(object? sender, WebViewSessionState session)
    {
        // Update UI based on session state if needed
        _loggingService?.LogInfo($"Session state changed for engine: {session.EngineId}");
    }

    private void OnMemoryCleanupPerformed(object? sender, string message)
    {
        _loggingService?.LogInfo($"Memory cleanup: {message}");
    }

    public async void RefreshWebView(RefreshType refreshType = RefreshType.Reload)
    {
        if (_sessionManager != null && _isWebViewInitialized)
        {
            try
            {
                await _sessionManager.RefreshCurrentEngineAsync(refreshType);
            }
            catch (Exception ex)
            {
                _loggingService?.LogError("Failed to refresh with session manager", ex);
                // Fallback to traditional refresh
                RefreshWebViewTraditional();
            }
        }
        else
        {
            RefreshWebViewTraditional();
        }
    }

    private void RefreshWebViewTraditional()
    {
        if (_isWebViewInitialized && _selectedEngine != null)
        {
            try
            {
                WebViewControl.CoreWebView2.Reload();
            }
            catch (Exception ex)
            {
                // Fallback to navigate if reload fails
                LoadEngineInWebView();
            }
        }
    }

    private void RefreshFAB_Click(object sender, MouseButtonEventArgs e)
    {
        RefreshWebView();
    }

    private void FooterRefresh_Click(object sender, RoutedEventArgs e)
    {
        RefreshWebView();
    }

    private void RefreshMenu_RightClick(object sender, MouseButtonEventArgs e)
    {
        RefreshOptionsPopup.IsOpen = true;
    }

    private void RefreshReload_Click(object sender, RoutedEventArgs e)
    {
        RefreshOptionsPopup.IsOpen = false;
        RefreshWebView(RefreshType.Reload);
    }

    private void RefreshReset_Click(object sender, RoutedEventArgs e)
    {
        RefreshOptionsPopup.IsOpen = false;
        RefreshWebView(RefreshType.ResetToOriginal);
    }

    private void RefreshHard_Click(object sender, RoutedEventArgs e)
    {
        RefreshOptionsPopup.IsOpen = false;
        RefreshWebView(RefreshType.HardRefresh);
    }

    private void RefreshForce_Click(object sender, RoutedEventArgs e)
    {
        RefreshOptionsPopup.IsOpen = false;
        RefreshWebView(RefreshType.ForceRefresh);
    }

    private async void ClearSessions_Click(object sender, RoutedEventArgs e)
    {
        RefreshOptionsPopup.IsOpen = false;

        try
        {
            // Clear all cached sessions to fix URL loading issues
            if (_sessionManager != null)
            {
                _sessionManager.ClearAllSessions();
                _loggingService?.LogInfo("All sessions cleared by user request");

                // Show loading and reload current engine with fresh session
                if (_selectedEngine != null)
                {
                    ShowLoading();
                    await Task.Delay(500); // Brief delay for user feedback
                    await LoadEngineWithSessionManagerAsync(_selectedEngine);
                }

                // Show success message
                StatusText.Text = "Sessions cleared successfully - URLs should now load correctly";
            }
        }
        catch (Exception ex)
        {
            _loggingService?.LogError("Failed to clear sessions", ex);
            ShowError("Failed to clear sessions. Please try restarting the application.");
        }
    }

    private void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        // Handle keyboard shortcuts for refresh operations
        if (e.Key == Key.F5)
        {
            if (Keyboard.Modifiers == ModifierKeys.None)
            {
                // F5 - Standard reload
                RefreshWebView(RefreshType.Reload);
                e.Handled = true;
            }
            else if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                // Ctrl+F5 - Hard refresh
                RefreshWebView(RefreshType.HardRefresh);
                e.Handled = true;
            }
            else if (Keyboard.Modifiers == ModifierKeys.Shift)
            {
                // Shift+F5 - Force refresh
                RefreshWebView(RefreshType.ForceRefresh);
                e.Handled = true;
            }
        }
        else if (e.Key == Key.Home && Keyboard.Modifiers == ModifierKeys.Control)
        {
            // Ctrl+Home - Reset to original URL
            RefreshWebView(RefreshType.ResetToOriginal);
            e.Handled = true;
        }
        else if (e.Key == Key.R && Keyboard.Modifiers == ModifierKeys.Control)
        {
            // Ctrl+R - Standard reload (alternative to F5)
            RefreshWebView(RefreshType.Reload);
            e.Handled = true;
        }
    }

    private async void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        // Prevent the window from actually closing, hide it instead
        // Only allow closing if the application is shutting down
        if (!App.IsShuttingDown)
        {
            e.Cancel = true;
            this.Hide();
            System.Diagnostics.Debug.WriteLine("MainWindow: Closing cancelled, window hidden instead");
        }
        else
        {
            // Save current session before closing
            if (_sessionManager != null)
            {
                try
                {
                    await _sessionManager.SaveCurrentSessionAsync();
                    await _sessionManager.DisposeAsync();
                }
                catch (Exception ex)
                {
                    _loggingService?.LogError("Failed to cleanup session manager on close", ex);
                }
            }

            System.Diagnostics.Debug.WriteLine("MainWindow: Application is shutting down, allowing close");
        }
    }

    private async void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        // Auto-save when window is minimized
        if (WindowState == WindowState.Minimized && _sessionManager != null)
        {
            try
            {
                await _sessionManager.SaveCurrentSessionAsync();
                _loggingService?.LogInfo("Auto-saved session on window minimize");
            }
            catch (Exception ex)
            {
                _loggingService?.LogError("Failed to auto-save on window minimize", ex);
            }
        }
    }

    private async void MainWindow_Deactivated(object? sender, EventArgs e)
    {
        // Auto-save when window loses focus (user switches to another app)
        if (_sessionManager != null)
        {
            try
            {
                await _sessionManager.SaveCurrentSessionAsync();
                _loggingService?.LogInfo("Auto-saved session on window deactivate");
            }
            catch (Exception ex)
            {
                _loggingService?.LogError("Failed to auto-save on window deactivate", ex);
            }
        }
    }


}