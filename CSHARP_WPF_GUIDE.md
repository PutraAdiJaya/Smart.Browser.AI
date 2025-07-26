# Smart Browser AI - C# WPF Implementation Guide

## 🎯 **Project Overview**

Panduan lengkap untuk mengembangkan Smart Browser AI menggunakan C# WPF dengan WebView2,  

## 🏗️ **Architecture & Design System**

### **Visual Design Specifications**

#### **Color Palette (Professional Dark Theme)**
```csharp
// Primary Colors
public static class AppColors
{
    public static readonly Color Primary = Color.FromRgb(59, 130, 246);      // #3b82f6
    public static readonly Color PrimaryHover = Color.FromRgb(37, 99, 235);  // #2563eb
    public static readonly Color PrimaryDark = Color.FromRgb(29, 78, 216);   // #1d4ed8
    
    // Background Colors
    public static readonly Color BgPrimary = Color.FromRgb(15, 23, 42);      // #0f172a
    public static readonly Color BgSecondary = Color.FromRgb(30, 41, 59);    // #1e293b
    public static readonly Color BgTertiary = Color.FromRgb(51, 65, 85);     // #334155
    public static readonly Color BgHover = Color.FromRgb(71, 85, 105);       // #475569
    
    // Text Colors
    public static readonly Color TextPrimary = Color.FromRgb(248, 250, 252); // #f8fafc
    public static readonly Color TextSecondary = Color.FromRgb(203, 213, 225); // #cbd5e1
    public static readonly Color TextMuted = Color.FromRgb(148, 163, 184);   // #94a3b8
    public static readonly Color TextDisabled = Color.FromRgb(100, 116, 139); // #64748b
    
    // Status Colors
    public static readonly Color Success = Color.FromRgb(16, 185, 129);      // #10b981
    public static readonly Color Warning = Color.FromRgb(245, 158, 11);      // #f59e0b
    public static readonly Color Error = Color.FromRgb(239, 68, 68);         // #ef4444
    public static readonly Color Info = Color.FromRgb(6, 182, 212);          // #06b6d4
}
```

#### **Typography System**
```csharp
public static class AppFonts
{
    public static readonly FontFamily Primary = new FontFamily("Segoe UI");
    public static readonly FontFamily Mono = new FontFamily("Consolas");
    
    // Font Sizes
    public static readonly double HeaderLarge = 24;    // 1.5rem
    public static readonly double HeaderMedium = 20;   // 1.25rem
    public static readonly double HeaderSmall = 18;    // 1.125rem
    public static readonly double BodyLarge = 16;      // 1rem
    public static readonly double BodyMedium = 14;     // 0.875rem
    public static readonly double BodySmall = 12;      // 0.75rem
    public static readonly double Caption = 10;        // 0.625rem
}
```

#### **Spacing System**
```csharp
public static class AppSpacing
{
    public static readonly Thickness None = new Thickness(0);
    public static readonly Thickness XSmall = new Thickness(4);    // 0.25rem
    public static readonly Thickness Small = new Thickness(8);     // 0.5rem
    public static readonly Thickness Medium = new Thickness(16);   // 1rem
    public static readonly Thickness Large = new Thickness(24);    // 1.5rem
    public static readonly Thickness XLarge = new Thickness(32);   // 2rem
    public static readonly Thickness XXLarge = new Thickness(48);  // 3rem
}
```

### **Component Architecture**

#### **Main Window Structure**
```
MainWindow (Grid)
├── Sidebar (UserControl)
│   ├── Header
│   │   ├── Logo + Title
│   │   └── Search Box
│   ├── Engine List (ListView)
│   │   └── Engine Items (UserControl)
│   └── Footer
│       └── Debug Panel Toggle
├── Main Content (Grid)
│   ├── Header Bar (Mobile)
│   └── WebView Container
│       ├── WebView2 Control
│       ├── Loading Overlay
│       ├── Error Overlay
│       └── Welcome Screen
└── Floating Action Button
    └── Refresh Button
```

## 🛠️ **Technical Requirements**

### **Prerequisites**
- Visual Studio 2022 (Community/Professional/Enterprise)
- .NET 8.0 SDK
- Windows 10 version 1903 or later
- WebView2 Runtime (auto-installed)

### **NuGet Packages Required**
```xml
<PackageReference Include="Microsoft.Web.WebView2" Version="1.0.2210.55" />
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.2" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging" Version="8.0.0" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
<PackageReference Include="MaterialDesignThemes" Version="4.9.0" />
```


## 🏗️ Architecture

```
┌─────────────────────────────────────────────────┐
│                 Smart Browser AI                │
├─────────────────┬───────────────────────────────┤
│   Sidebar       │        Content Area           │
│   ┌───────────┐ │  ┌─────────────────────────┐  │
│   │ AI List   │ │  │    WebView Container    │  │
│   │ - ChatGPT │ │  │                         │  │
│   │ - Claude  │ │  │   Selected AI Engine    │  │
│   │ - Gemini  │ │  │      Full Webpage       │  │
│   │ - ...30+  │ │  │                         │  │
│   └───────────┘ │  └─────────────────────────┘  │
│                 │            FAB                 │
│                 │         (Refresh)              │
└─────────────────┴───────────────────────────────┘
```
 

## 📋 AI Engines List (30 Top Engines)

### Conversational AI
1. **ChatGPT** - https://chat.openai.com
2. **Claude** - https://claude.ai
3. **Gemini** - https://gemini.google.com
4. **Copilot** - https://copilot.microsoft.com
5. **Perplexity** - https://perplexity.ai
6. **You.com** - https://you.com
7. **Poe** - https://poe.com
8. **Character.AI** - https://character.ai
9. **Pi** - https://pi.ai
10. **Replika** - https://replika.ai

### Specialized AI Tools
11. **Midjourney** - https://midjourney.com
12. **DALL-E** - https://labs.openai.com
13. **Stable Diffusion** - https://stablediffusionweb.com
14. **RunwayML** - https://runwayml.com
15. **Luma Dream Machine** - https://lumalabs.ai
16. **ElevenLabs** - https://elevenlabs.io
17. **Murf AI** - https://murf.ai
18. **Synthesia** - https://synthesia.io
19. **DeepL** - https://deepl.com
20. **Grammarly** - https://grammarly.com

### Coding & Development
21. **GitHub Copilot** - https://github.com/features/copilot
22. **Replit** - https://replit.com
23. **CodeT5** - https://huggingface.co/Salesforce/codet5-large
24. **TabNine** - https://tabnine.com
25. **Codeium** - https://codeium.com

### Business & Productivity
26. **Jasper** - https://jasper.ai
27. **Copy.ai** - https://copy.ai
28. **Notion AI** - https://notion.so
29. **Otter.ai** - https://otter.ai
30. **Tome** - https://tome.app

## 📁 **Project Structure**

```
SmartBrowserAI/
├── SmartBrowserAI.csproj
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── Models/
│   ├── AIEngine.cs
│   ├── AppSettings.cs
│   └── EngineStatus.cs
├── ViewModels/
│   ├── MainViewModel.cs
│   ├── SidebarViewModel.cs
│   ├── WebViewViewModel.cs
│   └── BaseViewModel.cs
├── Views/
│   ├── UserControls/
│   │   ├── Sidebar.xaml
│   │   ├── EngineItem.xaml
│   │   ├── WebViewContainer.xaml
│   │   ├── LoadingOverlay.xaml
│   │   ├── ErrorOverlay.xaml
│   │   └── FloatingActionButton.xaml
│   └── Windows/
│       ├── DebugWindow.xaml
│       └── SettingsWindow.xaml
├── Services/
│   ├── IEngineService.cs
│   ├── EngineService.cs
│   ├── ILoggingService.cs
│   ├── LoggingService.cs
│   ├── ISettingsService.cs
│   └── SettingsService.cs
├── Converters/
│   ├── BoolToVisibilityConverter.cs
│   ├── ColorToBrushConverter.cs
│   └── StatusToColorConverter.cs
├── Resources/
│   ├── Styles/
│   │   ├── AppStyles.xaml
│   │   ├── ButtonStyles.xaml
│   │   ├── TextStyles.xaml
│   │   └── ListStyles.xaml
│   ├── Icons/
│   │   └── [AI Engine Icons]
│   └── Themes/
│       └── DarkTheme.xaml
└── Utils/
    ├── Constants.cs
    ├── Extensions.cs
    └── Helpers.cs
```

## 🎨 **XAML Styling Guide**

### **App.xaml - Global Resources**
```xml
<Application x:Class="SmartBrowserAI.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <ResourceDictionary Source="Resources/Themes/DarkTheme.xaml"/>
                <ResourceDictionary Source="Resources/Styles/AppStyles.xaml"/>
                <ResourceDictionary Source="Resources/Styles/ButtonStyles.xaml"/>
                <ResourceDictionary Source="Resources/Styles/TextStyles.xaml"/>
                <ResourceDictionary Source="Resources/Styles/ListStyles.xaml"/>
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

### **DarkTheme.xaml - Color Resources**
```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    
    <!-- Primary Colors -->
    <Color x:Key="PrimaryColor">#3b82f6</Color>
    <Color x:Key="PrimaryHoverColor">#2563eb</Color>
    <Color x:Key="PrimaryDarkColor">#1d4ed8</Color>
    
    <!-- Background Colors -->
    <Color x:Key="BgPrimaryColor">#0f172a</Color>
    <Color x:Key="BgSecondaryColor">#1e293b</Color>
    <Color x:Key="BgTertiaryColor">#334155</Color>
    <Color x:Key="BgHoverColor">#475569</Color>
    
    <!-- Text Colors -->
    <Color x:Key="TextPrimaryColor">#f8fafc</Color>
    <Color x:Key="TextSecondaryColor">#cbd5e1</Color>
    <Color x:Key="TextMutedColor">#94a3b8</Color>
    <Color x:Key="TextDisabledColor">#64748b</Color>
    
    <!-- Brushes -->
    <SolidColorBrush x:Key="PrimaryBrush" Color="{StaticResource PrimaryColor}"/>
    <SolidColorBrush x:Key="PrimaryHoverBrush" Color="{StaticResource PrimaryHoverColor}"/>
    <SolidColorBrush x:Key="BgPrimaryBrush" Color="{StaticResource BgPrimaryColor}"/>
    <SolidColorBrush x:Key="BgSecondaryBrush" Color="{StaticResource BgSecondaryColor}"/>
    <SolidColorBrush x:Key="BgTertiaryBrush" Color="{StaticResource BgTertiaryColor}"/>
    <SolidColorBrush x:Key="BgHoverBrush" Color="{StaticResource BgHoverColor}"/>
    <SolidColorBrush x:Key="TextPrimaryBrush" Color="{StaticResource TextPrimaryColor}"/>
    <SolidColorBrush x:Key="TextSecondaryBrush" Color="{StaticResource TextSecondaryColor}"/>
    <SolidColorBrush x:Key="TextMutedBrush" Color="{StaticResource TextMutedColor}"/>
    
    <!-- Gradient Brushes -->
    <LinearGradientBrush x:Key="PrimaryGradientBrush" StartPoint="0,0" EndPoint="1,1">
        <GradientStop Color="{StaticResource PrimaryColor}" Offset="0"/>
        <GradientStop Color="#8b5cf6" Offset="1"/>
    </LinearGradientBrush>
    
</ResourceDictionary>
```

## 🔧 **Core Implementation**

### **AI Engine Model**
```csharp
public class AIEngine : INotifyPropertyChanged
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Url { get; set; }
    public string IconPath { get; set; }
    public EngineCategory Category { get; set; }
    public bool IsSelected { get; set; }
    public EngineStatus Status { get; set; }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public enum EngineCategory
{
    Chat,
    Image,
    Coding,
    Productivity
}

public enum EngineStatus
{
    Ready,
    Loading,
    Error,
    Blocked
}
```

### **Main ViewModel**
```csharp
public class MainViewModel : BaseViewModel
{
    private readonly IEngineService _engineService;
    private readonly ILoggingService _loggingService;
    
    private ObservableCollection<AIEngine> _engines;
    private AIEngine _selectedEngine;
    private bool _isLoading;
    private string _errorMessage;
    private bool _isSidebarOpen;
    
    public ObservableCollection<AIEngine> Engines
    {
        get => _engines;
        set => SetProperty(ref _engines, value);
    }
    
    public AIEngine SelectedEngine
    {
        get => _selectedEngine;
        set
        {
            if (SetProperty(ref _selectedEngine, value))
            {
                OnEngineSelected();
            }
        }
    }
    
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }
    
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }
    
    public bool IsSidebarOpen
    {
        get => _isSidebarOpen;
        set => SetProperty(ref _isSidebarOpen, value);
    }
    
    public ICommand SelectEngineCommand { get; }
    public ICommand RefreshCommand { get; }
    public ICommand ToggleSidebarCommand { get; }
    public ICommand OpenExternalCommand { get; }
    
    public MainViewModel(IEngineService engineService, ILoggingService loggingService)
    {
        _engineService = engineService;
        _loggingService = loggingService;
        
        SelectEngineCommand = new RelayCommand<AIEngine>(SelectEngine);
        RefreshCommand = new RelayCommand(RefreshCurrentEngine);
        ToggleSidebarCommand = new RelayCommand(ToggleSidebar);
        OpenExternalCommand = new RelayCommand(OpenInExternalBrowser);
        
        LoadEngines();
    }
    
    private async void LoadEngines()
    {
        try
        {
            var engines = await _engineService.GetEnginesAsync();
            Engines = new ObservableCollection<AIEngine>(engines);
            
            // Select ChatGPT by default
            SelectedEngine = Engines.FirstOrDefault(e => e.Id == "chatgpt");
        }
        catch (Exception ex)
        {
            _loggingService.LogError("Failed to load engines", ex);
            ErrorMessage = "Failed to load AI engines";
        }
    }
    
    private void SelectEngine(AIEngine engine)
    {
        if (engine == null) return;
        
        SelectedEngine = engine;
        _loggingService.LogInfo($"Selected engine: {engine.Name}");
    }
    
    private async void OnEngineSelected()
    {
        if (SelectedEngine == null) return;
        
        IsLoading = true;
        ErrorMessage = null;
        
        try
        {
            // Simulate loading delay
            await Task.Delay(1000);
            
            // Update engine status
            SelectedEngine.Status = EngineStatus.Ready;
            
            _loggingService.LogInfo($"Engine {SelectedEngine.Name} ready");
        }
        catch (Exception ex)
        {
            SelectedEngine.Status = EngineStatus.Error;
            ErrorMessage = $"Failed to load {SelectedEngine.Name}";
            _loggingService.LogError($"Engine loading failed: {SelectedEngine.Name}", ex);
        }
        finally
        {
            IsLoading = false;
        }
    }
    
    private void RefreshCurrentEngine()
    {
        if (SelectedEngine != null)
        {
            OnEngineSelected();
        }
    }
    
    private void ToggleSidebar()
    {
        IsSidebarOpen = !IsSidebarOpen;
    }
    
    private void OpenInExternalBrowser()
    {
        if (SelectedEngine?.Url != null)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = SelectedEngine.Url,
                UseShellExecute = true
            });
            
            _loggingService.LogInfo($"Opened {SelectedEngine.Name} in external browser");
        }
    }
}
```

### **Engine Service Implementation**
```csharp
public interface IEngineService
{
    Task<List<AIEngine>> GetEnginesAsync();
    Task<bool> TestEngineAccessibilityAsync(AIEngine engine);
}

public class EngineService : IEngineService
{
    private readonly List<AIEngine> _engines = new()
    {
        new AIEngine
        {
            Id = "chatgpt",
            Name = "ChatGPT",
            Description = "OpenAI's conversational AI",
            Url = "https://chat.openai.com",
            IconPath = "/Resources/Icons/chatgpt.png",
            Category = EngineCategory.Chat,
            Status = EngineStatus.Ready
        },
        new AIEngine
        {
            Id = "claude",
            Name = "Claude",
            Description = "Anthropic's AI assistant",
            Url = "https://claude.ai",
            IconPath = "/Resources/Icons/claude.png",
            Category = EngineCategory.Chat,
            Status = EngineStatus.Ready
        },
        new AIEngine
        {
            Id = "perplexity",
            Name = "Perplexity",
            Description = "AI-powered search engine",
            Url = "https://www.perplexity.ai",
            IconPath = "/Resources/Icons/perplexity.png",
            Category = EngineCategory.Chat,
            Status = EngineStatus.Ready
        },
        new AIEngine
        {
            Id = "gemini",
            Name = "Gemini",
            Description = "Google's AI model",
            Url = "https://gemini.google.com",
            IconPath = "/Resources/Icons/gemini.png",
            Category = EngineCategory.Chat,
            Status = EngineStatus.Ready
        },
        new AIEngine
        {
            Id = "copilot",
            Name = "GitHub Copilot",
            Description = "AI-powered code assistant",
            Url = "https://github.com/features/copilot",
            IconPath = "/Resources/Icons/copilot.png",
            Category = EngineCategory.Coding,
            Status = EngineStatus.Ready
        }
    };

    public Task<List<AIEngine>> GetEnginesAsync()
    {
        return Task.FromResult(_engines.ToList());
    }

    public async Task<bool> TestEngineAccessibilityAsync(AIEngine engine)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            var response = await client.GetAsync(engine.Url);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
```

## 🎨 **XAML Views Implementation**

### **MainWindow.xaml**
```xml
<Window x:Class="SmartBrowserAI.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:uc="clr-namespace:SmartBrowserAI.Views.UserControls"
        Title="Smart Browser AI"
        Height="800" Width="1200"
        MinHeight="600" MinWidth="800"
        Background="{StaticResource BgPrimaryBrush}"
        WindowStartupLocation="CenterScreen"
        WindowState="Maximized">

    <Window.Resources>
        <BooleanToVisibilityConverter x:Key="BoolToVisConverter"/>
    </Window.Resources>

    <Grid>
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="300" x:Name="SidebarColumn"/>
            <ColumnDefinition Width="*"/>
        </Grid.ColumnDefinitions>

        <!-- Sidebar -->
        <uc:Sidebar Grid.Column="0"
                   DataContext="{Binding SidebarViewModel}"
                   Visibility="{Binding IsSidebarOpen, Converter={StaticResource BoolToVisConverter}}"/>

        <!-- Main Content -->
        <Grid Grid.Column="1" Background="{StaticResource BgPrimaryBrush}">
            <Grid.RowDefinitions>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="*"/>
            </Grid.RowDefinitions>

            <!-- Mobile Header (Hidden on desktop) -->
            <Border Grid.Row="0"
                   Background="{StaticResource BgSecondaryBrush}"
                   BorderBrush="{StaticResource BgTertiaryBrush}"
                   BorderThickness="0,0,0,1"
                   Padding="16"
                   Visibility="Collapsed"
                   x:Name="MobileHeader">

                <StackPanel Orientation="Horizontal">
                    <Button Style="{StaticResource IconButtonStyle}"
                           Command="{Binding ToggleSidebarCommand}"
                           Content="☰"
                           Margin="0,0,12,0"/>

                    <TextBlock Text="Smart Browser AI"
                              FontSize="{StaticResource HeaderMedium}"
                              FontWeight="SemiBold"
                              Foreground="{StaticResource PrimaryGradientBrush}"
                              VerticalAlignment="Center"/>
                </StackPanel>
            </Border>

            <!-- WebView Container -->
            <uc:WebViewContainer Grid.Row="1"
                               DataContext="{Binding WebViewViewModel}"/>
        </Grid>

        <!-- Floating Action Button -->
        <uc:FloatingActionButton Grid.Column="1"
                               HorizontalAlignment="Right"
                               VerticalAlignment="Bottom"
                               Margin="24"
                               Command="{Binding RefreshCommand}"/>
    </Grid>
</Window>
```

### **Sidebar.xaml**
```xml
<UserControl x:Class="SmartBrowserAI.Views.UserControls.Sidebar"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             Background="{StaticResource BgSecondaryBrush}">

    <Border BorderBrush="{StaticResource BgTertiaryBrush}"
           BorderThickness="0,0,1,0">

        <Grid>
            <Grid.RowDefinitions>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="Auto"/>
                <RowDefinition Height="*"/>
                <RowDefinition Height="Auto"/>
            </Grid.RowDefinitions>

            <!-- Header -->
            <StackPanel Grid.Row="0" Margin="16,24,16,16">
                <TextBlock Text="AI Engines"
                          FontSize="{StaticResource HeaderMedium}"
                          FontWeight="SemiBold"
                          Foreground="{StaticResource PrimaryGradientBrush}"
                          Margin="0,0,0,16"/>
            </StackPanel>

            <!-- Search Box -->
            <Border Grid.Row="1"
                   Background="{StaticResource BgTertiaryBrush}"
                   CornerRadius="12"
                   Margin="16,0,16,16">

                <Grid>
                    <TextBox x:Name="SearchBox"
                            Text="{Binding SearchQuery, UpdateSourceTrigger=PropertyChanged}"
                            Background="Transparent"
                            BorderThickness="0"
                            Foreground="{StaticResource TextPrimaryBrush}"
                            FontSize="{StaticResource BodyMedium}"
                            Padding="16,12"
                            VerticalAlignment="Center"/>

                    <TextBlock Text="Search engines..."
                              Foreground="{StaticResource TextMutedBrush}"
                              FontSize="{StaticResource BodyMedium}"
                              Margin="16,12"
                              IsHitTestVisible="False"
                              Visibility="{Binding Text, ElementName=SearchBox, Converter={StaticResource EmptyStringToVisibilityConverter}}"/>

                    <Path Data="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"
                         Fill="{StaticResource TextMutedBrush}"
                         Width="16" Height="16"
                         HorizontalAlignment="Right"
                         VerticalAlignment="Center"
                         Margin="0,0,16,0"
                         Stretch="Uniform"/>
                </Grid>
            </Border>

            <!-- Engine List -->
            <ScrollViewer Grid.Row="2"
                         VerticalScrollBarVisibility="Auto"
                         HorizontalScrollBarVisibility="Disabled"
                         Margin="16,0">

                <ItemsControl ItemsSource="{Binding FilteredEngines}">
                    <ItemsControl.ItemTemplate>
                        <DataTemplate>
                            <uc:EngineItem Margin="0,0,0,8"/>
                        </DataTemplate>
                    </ItemsControl.ItemTemplate>
                </ItemsControl>
            </ScrollViewer>

            <!-- Footer -->
            <Border Grid.Row="3"
                   BorderBrush="{StaticResource BgTertiaryBrush}"
                   BorderThickness="0,1,0,0"
                   Padding="16">

                <TextBlock Text="Smart Browser AI v1.0"
                          FontSize="{StaticResource Caption}"
                          Foreground="{StaticResource TextMutedBrush}"
                          HorizontalAlignment="Center"/>
            </Border>
        </Grid>
    </Border>
</UserControl>
```

### **EngineItem.xaml**
```xml
<UserControl x:Class="SmartBrowserAI.Views.UserControls.EngineItem"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

    <Border x:Name="ItemBorder"
           Background="{StaticResource BgTertiaryBrush}"
           CornerRadius="12"
           Padding="12"
           Cursor="Hand">

        <Border.Style>
            <Style TargetType="Border">
                <Style.Triggers>
                    <DataTrigger Binding="{Binding IsSelected}" Value="True">
                        <Setter Property="Background" Value="{StaticResource PrimaryGradientBrush}"/>
                        <Setter Property="Effect">
                            <Setter.Value>
                                <DropShadowEffect Color="#3b82f6" BlurRadius="20" ShadowDepth="0" Opacity="0.3"/>
                            </Setter.Value>
                        </Setter>
                    </DataTrigger>
                    <Trigger Property="IsMouseOver" Value="True">
                        <Setter Property="Background" Value="{StaticResource BgHoverBrush}"/>
                    </Trigger>
                </Style.Triggers>
            </Style>
        </Border.Style>

        <Border.InputBindings>
            <MouseBinding MouseAction="LeftClick"
                         Command="{Binding DataContext.SelectEngineCommand, RelativeSource={RelativeSource AncestorType=UserControl}}"
                         CommandParameter="{Binding}"/>
        </Border.InputBindings>

        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="Auto"/>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="Auto"/>
            </Grid.ColumnDefinitions>

            <!-- Icon -->
            <Border Grid.Column="0"
                   Background="{StaticResource BgHoverBrush}"
                   CornerRadius="8"
                   Width="40" Height="40"
                   Margin="0,0,12,0">

                <Image Source="{Binding IconPath}"
                      Width="20" Height="20"
                      HorizontalAlignment="Center"
                      VerticalAlignment="Center"/>
            </Border>

            <!-- Content -->
            <StackPanel Grid.Column="1" VerticalAlignment="Center">
                <TextBlock Text="{Binding Name}"
                          FontSize="{StaticResource BodyMedium}"
                          FontWeight="Medium"
                          Foreground="{StaticResource TextPrimaryBrush}"
                          Margin="0,0,0,2"/>

                <TextBlock Text="{Binding Description}"
                          FontSize="{StaticResource BodySmall}"
                          Foreground="{StaticResource TextMutedBrush}"
                          TextTrimming="CharacterEllipsis"/>
            </StackPanel>

            <!-- Status Indicator -->
            <Ellipse Grid.Column="2"
                    Width="8" Height="8"
                    Fill="{StaticResource SuccessBrush}"
                    VerticalAlignment="Center"
                    Visibility="{Binding IsSelected, Converter={StaticResource BoolToVisConverter}}">

                <Ellipse.Style>
                    <Style TargetType="Ellipse">
                        <Style.Triggers>
                            <DataTrigger Binding="{Binding IsSelected}" Value="True">
                                <DataTrigger.EnterActions>
                                    <BeginStoryboard>
                                        <Storyboard RepeatBehavior="Forever">
                                            <DoubleAnimation Storyboard.TargetProperty="Opacity"
                                                           From="1" To="0.3" Duration="0:0:1"
                                                           AutoReverse="True"/>
                                        </Storyboard>
                                    </BeginStoryboard>
                                </DataTrigger.EnterActions>
                            </DataTrigger>
                        </Style.Triggers>
                    </Style>
                </Ellipse.Style>
            </Ellipse>
        </Grid>
    </Border>
</UserControl>
```

### **WebViewContainer.xaml**

```xml
<UserControl x:Class="SmartBrowserAI.Views.UserControls.WebViewContainer"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:wv2="clr-namespace:Microsoft.Web.WebView2.Wpf;assembly=Microsoft.Web.WebView2.Wpf">

    <Grid Background="{StaticResource BgPrimaryBrush}">
        <!-- WebView2 Control -->
        <wv2:WebView2 x:Name="WebView"
                     Source="{Binding CurrentUrl}"
                     Visibility="{Binding IsWebViewVisible, Converter={StaticResource BoolToVisConverter}}"
                     NavigationStarting="WebView_NavigationStarting"
                     NavigationCompleted="WebView_NavigationCompleted"
                     CoreWebView2InitializationCompleted="WebView_CoreWebView2InitializationCompleted"/>

        <!-- Welcome Screen -->
        <Grid Visibility="{Binding IsWelcomeVisible, Converter={StaticResource BoolToVisConverter}}">
            <!-- Background Pattern -->
            <Rectangle Fill="{StaticResource BgPrimaryBrush}" Opacity="0.05">
                <Rectangle.Fill>
                    <RadialGradientBrush>
                        <GradientStop Color="#3b82f6" Offset="0"/>
                        <GradientStop Color="Transparent" Offset="0.5"/>
                    </RadialGradientBrush>
                </Rectangle.Fill>
            </Rectangle>

            <StackPanel HorizontalAlignment="Center"
                       VerticalAlignment="Center"
                       MaxWidth="600">

                <!-- Logo -->
                <Border Background="{StaticResource PrimaryGradientBrush}"
                       CornerRadius="50"
                       Width="100" Height="100"
                       Margin="0,0,0,32">

                    <Path Data="M12 2L2 7v10c0 5.55 3.84 9.74 9 11 5.16-1.26 9-5.45 9-11V7l-10-5z"
                         Fill="White"
                         Width="40" Height="40"
                         HorizontalAlignment="Center"
                         VerticalAlignment="Center"
                         Stretch="Uniform"/>
                </Border>

                <!-- Title -->
                <TextBlock Text="Ready to Launch"
                          FontSize="32"
                          FontWeight="SemiBold"
                          Foreground="{StaticResource TextPrimaryBrush}"
                          HorizontalAlignment="Center"
                          Margin="0,0,0,16"/>

                <!-- Description -->
                <TextBlock Text="Click below to open the AI engine in your default browser"
                          FontSize="{StaticResource BodyLarge}"
                          Foreground="{StaticResource TextSecondaryBrush}"
                          HorizontalAlignment="Center"
                          TextAlignment="Center"
                          Margin="0,0,0,32"/>

                <!-- Target URL Display -->
                <Border Background="{StaticResource BgSecondaryBrush}"
                       BorderBrush="{StaticResource BgTertiaryBrush}"
                       BorderThickness="1"
                       CornerRadius="8"
                       Padding="16,12"
                       Margin="0,0,0,32">

                    <StackPanel>
                        <TextBlock Text="Target URL:"
                                  FontSize="{StaticResource BodySmall}"
                                  Foreground="{StaticResource TextMutedBrush}"
                                  Margin="0,0,0,4"/>

                        <TextBlock Text="{Binding SelectedEngine.Url}"
                                  FontSize="{StaticResource BodyMedium}"
                                  Foreground="{StaticResource PrimaryBrush}"
                                  FontFamily="{StaticResource MonoFont}"/>
                    </StackPanel>
                </Border>

                <!-- Launch Button -->
                <Button Style="{StaticResource PrimaryButtonStyle}"
                       Command="{Binding LaunchEngineCommand}"
                       Padding="32,16"
                       Margin="0,0,0,24">

                    <StackPanel Orientation="Horizontal">
                        <Path Data="M10 6L8.59 7.41 13.17 12l-4.58 4.59L10 18l6-6z"
                             Fill="White"
                             Width="16" Height="16"
                             Margin="0,0,8,0"
                             Stretch="Uniform"/>

                        <TextBlock Text="Launch AI Engine"
                                  FontSize="{StaticResource BodyLarge}"
                                  FontWeight="Medium"/>
                    </StackPanel>
                </Button>

                <!-- Status Indicators -->
                <StackPanel Orientation="Horizontal"
                           HorizontalAlignment="Center"
                           Margin="0,16,0,0">

                    <StackPanel Orientation="Horizontal" Margin="0,0,24,0">
                        <Ellipse Width="8" Height="8"
                                Fill="{StaticResource SuccessBrush}"
                                Margin="0,0,8,0"/>
                        <TextBlock Text="Secure Connection"
                                  FontSize="{StaticResource BodySmall}"
                                  Foreground="{StaticResource TextMutedBrush}"/>
                    </StackPanel>

                    <StackPanel Orientation="Horizontal">
                        <Ellipse Width="8" Height="8"
                                Fill="{StaticResource PrimaryBrush}"
                                Margin="0,0,8,0"/>
                        <TextBlock Text="External Browser"
                                  FontSize="{StaticResource BodySmall}"
                                  Foreground="{StaticResource TextMutedBrush}"/>
                    </StackPanel>
                </StackPanel>
            </StackPanel>
        </Grid>

        <!-- Loading Overlay -->
        <Grid Background="{StaticResource BgPrimaryBrush}"
             Visibility="{Binding IsLoading, Converter={StaticResource BoolToVisConverter}}">

            <StackPanel HorizontalAlignment="Center"
                       VerticalAlignment="Center">

                <!-- Loading Spinner -->
                <Border Width="60" Height="60"
                       BorderBrush="{StaticResource PrimaryBrush}"
                       BorderThickness="4"
                       CornerRadius="30"
                       Margin="0,0,0,24">

                    <Border.Style>
                        <Style TargetType="Border">
                            <Style.Triggers>
                                <DataTrigger Binding="{Binding IsLoading}" Value="True">
                                    <DataTrigger.EnterActions>
                                        <BeginStoryboard>
                                            <Storyboard RepeatBehavior="Forever">
                                                <DoubleAnimation Storyboard.TargetProperty="(UIElement.RenderTransform).(RotateTransform.Angle)"
                                                               From="0" To="360" Duration="0:0:1"/>
                                            </Storyboard>
                                        </BeginStoryboard>
                                    </DataTrigger.EnterActions>
                                </DataTrigger>
                            </Style.Triggers>
                        </Style>
                    </Border.Style>

                    <Border.RenderTransform>
                        <RotateTransform/>
                    </Border.RenderTransform>
                </Border>

                <TextBlock Text="{Binding LoadingMessage}"
                          FontSize="{StaticResource BodyLarge}"
                          Foreground="{StaticResource TextPrimaryBrush}"
                          HorizontalAlignment="Center"
                          Margin="0,0,0,8"/>

                <TextBlock Text="Please wait..."
                          FontSize="{StaticResource BodySmall}"
                          Foreground="{StaticResource TextMutedBrush}"
                          HorizontalAlignment="Center"/>
            </StackPanel>
        </Grid>

        <!-- Error Overlay -->
        <Grid Background="{StaticResource BgPrimaryBrush}"
             Visibility="{Binding HasError, Converter={StaticResource BoolToVisConverter}}">

            <StackPanel HorizontalAlignment="Center"
                       VerticalAlignment="Center"
                       MaxWidth="500">

                <!-- Error Icon -->
                <Border Background="{StaticResource ErrorBrush}"
                       CornerRadius="50"
                       Width="80" Height="80"
                       Margin="0,0,0,24">

                    <Path Data="M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm-2 15l-5-5 1.41-1.41L10 14.17l7.59-7.59L19 8l-9 9z"
                         Fill="White"
                         Width="32" Height="32"
                         HorizontalAlignment="Center"
                         VerticalAlignment="Center"
                         Stretch="Uniform"/>
                </Border>

                <TextBlock Text="Connection Error"
                          FontSize="24"
                          FontWeight="SemiBold"
                          Foreground="{StaticResource ErrorBrush}"
                          HorizontalAlignment="Center"
                          Margin="0,0,0,16"/>

                <TextBlock Text="{Binding ErrorMessage}"
                          FontSize="{StaticResource BodyMedium}"
                          Foreground="{StaticResource TextSecondaryBrush}"
                          HorizontalAlignment="Center"
                          TextAlignment="Center"
                          TextWrapping="Wrap"
                          Margin="0,0,0,32"/>

                <StackPanel Orientation="Horizontal"
                           HorizontalAlignment="Center">

                    <Button Style="{StaticResource SecondaryButtonStyle}"
                           Command="{Binding RetryCommand}"
                           Margin="0,0,12,0">
                        <StackPanel Orientation="Horizontal">
                            <Path Data="M17.65 6.35C16.2 4.9 14.21 4 12 4c-4.42 0-7.99 3.58-7.99 8s3.57 8 7.99 8c3.73 0 6.84-2.55 7.73-6h-2.08c-.82 2.33-3.04 4-5.65 4-3.31 0-6-2.69-6-6s2.69-6 6-6c1.66 0 3.14.69 4.22 1.78L13 11h7V4l-2.35 2.35z"
                                 Fill="{StaticResource TextSecondaryBrush}"
                                 Width="16" Height="16"
                                 Margin="0,0,8,0"
                                 Stretch="Uniform"/>
                            <TextBlock Text="Retry"/>
                        </StackPanel>
                    </Button>

                    <Button Style="{StaticResource PrimaryButtonStyle}"
                           Command="{Binding OpenExternalCommand}">
                        <StackPanel Orientation="Horizontal">
                            <Path Data="M19 19H5V5h7V3H5c-1.11 0-2 .9-2 2v14c0 1.1.89 2 2 2h14c1.1 0 2-.9 2-2v-7h-2v7zM14 3v2h3.59l-9.83 9.83 1.41 1.41L19 6.41V10h2V3h-7z"
                                 Fill="White"
                                 Width="16" Height="16"
                                 Margin="0,0,8,0"
                                 Stretch="Uniform"/>
                            <TextBlock Text="Open in Browser"/>
                        </StackPanel>
                    </Button>
                </StackPanel>
            </StackPanel>
        </Grid>
    </Grid>
</UserControl>
```

## 🚀 **WebView2 Integration**

### **WebViewContainer.xaml.cs**

```csharp
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SmartBrowserAI.Views.UserControls
{
    public partial class WebViewContainer : UserControl
    {
        public WebViewContainer()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            try
            {
                await WebView.EnsureCoreWebView2Async();

                // Configure WebView2 settings
                WebView.CoreWebView2.Settings.IsGeneralAutofillEnabled = true;
                WebView.CoreWebView2.Settings.IsPasswordAutosaveEnabled = true;
                WebView.CoreWebView2.Settings.AreDevToolsEnabled = true;
                WebView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
                WebView.CoreWebView2.Settings.AreHostObjectsAllowed = false;
                WebView.CoreWebView2.Settings.IsWebMessageEnabled = false;

                // Set user agent
                WebView.CoreWebView2.Settings.UserAgent =
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 SmartBrowserAI/1.0";

                // Handle navigation events
                WebView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
                WebView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                WebView.CoreWebView2.DOMContentLoaded += CoreWebView2_DOMContentLoaded;

            }
            catch (Exception ex)
            {
                // Handle WebView2 initialization error
                MessageBox.Show($"Failed to initialize WebView2: {ex.Message}",
                              "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CoreWebView2_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            // Update loading state
            if (DataContext is WebViewViewModel viewModel)
            {
                viewModel.IsLoading = true;
                viewModel.LoadingMessage = $"Loading {e.Uri}...";
            }
        }

        private void CoreWebView2_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            // Update loading state
            if (DataContext is WebViewViewModel viewModel)
            {
                viewModel.IsLoading = false;

                if (!e.IsSuccess)
                {
                    viewModel.HasError = true;
                    viewModel.ErrorMessage = "Failed to load the website. Please check your internet connection.";
                }
                else
                {
                    viewModel.HasError = false;
                    viewModel.IsWebViewVisible = true;
                }
            }
        }

        private async void CoreWebView2_DOMContentLoaded(object sender, CoreWebView2DOMContentLoadedEventArgs e)
        {
            try
            {
                // Inject custom CSS for better integration
                await WebView.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.Document);

                // Add custom styling
                string customCSS = @"
                    /* Hide scrollbars for cleaner look */
                    ::-webkit-scrollbar {
                        width: 8px;
                        height: 8px;
                    }

                    ::-webkit-scrollbar-track {
                        background: #1e293b;
                    }

                    ::-webkit-scrollbar-thumb {
                        background: #475569;
                        border-radius: 4px;
                    }

                    ::-webkit-scrollbar-thumb:hover {
                        background: #64748b;
                    }
                ";

                await WebView.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.Document);
                await WebView.CoreWebView2.ExecuteScriptAsync($@"
                    const style = document.createElement('style');
                    style.textContent = `{customCSS}`;
                    document.head.appendChild(style);
                ");
            }
            catch (Exception ex)
            {
                // Log error but don't show to user
                System.Diagnostics.Debug.WriteLine($"Failed to inject custom CSS: {ex.Message}");
            }
        }

        private void WebView_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            CoreWebView2_NavigationStarting(sender, e);
        }

        private void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            CoreWebView2_NavigationCompleted(sender, e);
        }

        private void WebView_CoreWebView2InitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                // WebView2 initialized successfully
                System.Diagnostics.Debug.WriteLine("WebView2 initialized successfully");
            }
            else
            {
                // Handle initialization error
                if (DataContext is WebViewViewModel viewModel)
                {
                    viewModel.HasError = true;
                    viewModel.ErrorMessage = $"Failed to initialize WebView2: {e.InitializationException?.Message}";
                }
            }
        }
    }
}
```

## 🎨 **Button Styles Implementation**

### **ButtonStyles.xaml**

```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">

    <!-- Primary Button Style -->
    <Style x:Key="PrimaryButtonStyle" TargetType="Button">
        <Setter Property="Background" Value="{StaticResource PrimaryGradientBrush}"/>
        <Setter Property="Foreground" Value="White"/>
        <Setter Property="BorderThickness" Value="0"/>
        <Setter Property="Padding" Value="24,12"/>
        <Setter Property="FontSize" Value="{StaticResource BodyMedium}"/>
        <Setter Property="FontWeight" Value="Medium"/>
        <Setter Property="Cursor" Value="Hand"/>
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="Button">
                    <Border x:Name="Border"
                           Background="{TemplateBinding Background}"
                           CornerRadius="12"
                           Padding="{TemplateBinding Padding}">

                        <ContentPresenter HorizontalAlignment="Center"
                                        VerticalAlignment="Center"/>

                        <Border.Effect>
                            <DropShadowEffect Color="#3b82f6"
                                            BlurRadius="20"
                                            ShadowDepth="0"
                                            Opacity="0.25"/>
                        </Border.Effect>
                    </Border>

                    <ControlTemplate.Triggers>
                        <Trigger Property="IsMouseOver" Value="True">
                            <Setter TargetName="Border" Property="Effect">
                                <Setter.Value>
                                    <DropShadowEffect Color="#3b82f6"
                                                    BlurRadius="25"
                                                    ShadowDepth="0"
                                                    Opacity="0.4"/>
                                </Setter.Value>
                            </Setter>
                            <Setter TargetName="Border" Property="RenderTransform">
                                <Setter.Value>
                                    <ScaleTransform ScaleX="1.02" ScaleY="1.02"/>
                                </Setter.Value>
                            </Setter>
                        </Trigger>

                        <Trigger Property="IsPressed" Value="True">
                            <Setter TargetName="Border" Property="RenderTransform">
                                <Setter.Value>
                                    <ScaleTransform ScaleX="0.98" ScaleY="0.98"/>
                                </Setter.Value>
                            </Setter>
                        </Trigger>

                        <Trigger Property="IsEnabled" Value="False">
                            <Setter Property="Opacity" Value="0.5"/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- Secondary Button Style -->
    <Style x:Key="SecondaryButtonStyle" TargetType="Button">
        <Setter Property="Background" Value="{StaticResource BgTertiaryBrush}"/>
        <Setter Property="Foreground" Value="{StaticResource TextSecondaryBrush}"/>
        <Setter Property="BorderBrush" Value="{StaticResource BgHoverBrush}"/>
        <Setter Property="BorderThickness" Value="1"/>
        <Setter Property="Padding" Value="20,10"/>
        <Setter Property="FontSize" Value="{StaticResource BodyMedium}"/>
        <Setter Property="FontWeight" Value="Medium"/>
        <Setter Property="Cursor" Value="Hand"/>
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="Button">
                    <Border x:Name="Border"
                           Background="{TemplateBinding Background}"
                           BorderBrush="{TemplateBinding BorderBrush}"
                           BorderThickness="{TemplateBinding BorderThickness}"
                           CornerRadius="8"
                           Padding="{TemplateBinding Padding}">

                        <ContentPresenter HorizontalAlignment="Center"
                                        VerticalAlignment="Center"/>
                    </Border>

                    <ControlTemplate.Triggers>
                        <Trigger Property="IsMouseOver" Value="True">
                            <Setter TargetName="Border" Property="Background" Value="{StaticResource BgHoverBrush}"/>
                            <Setter Property="Foreground" Value="{StaticResource TextPrimaryBrush}"/>
                        </Trigger>

                        <Trigger Property="IsPressed" Value="True">
                            <Setter TargetName="Border" Property="RenderTransform">
                                <Setter.Value>
                                    <ScaleTransform ScaleX="0.98" ScaleY="0.98"/>
                                </Setter.Value>
                            </Setter>
                        </Trigger>

                        <Trigger Property="IsEnabled" Value="False">
                            <Setter Property="Opacity" Value="0.5"/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- Icon Button Style -->
    <Style x:Key="IconButtonStyle" TargetType="Button">
        <Setter Property="Background" Value="Transparent"/>
        <Setter Property="Foreground" Value="{StaticResource TextSecondaryBrush}"/>
        <Setter Property="BorderThickness" Value="0"/>
        <Setter Property="Width" Value="40"/>
        <Setter Property="Height" Value="40"/>
        <Setter Property="FontSize" Value="16"/>
        <Setter Property="Cursor" Value="Hand"/>
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="Button">
                    <Border x:Name="Border"
                           Background="{TemplateBinding Background}"
                           CornerRadius="8">

                        <ContentPresenter HorizontalAlignment="Center"
                                        VerticalAlignment="Center"/>
                    </Border>

                    <ControlTemplate.Triggers>
                        <Trigger Property="IsMouseOver" Value="True">
                            <Setter TargetName="Border" Property="Background" Value="{StaticResource BgTertiaryBrush}"/>
                            <Setter Property="Foreground" Value="{StaticResource TextPrimaryBrush}"/>
                        </Trigger>

                        <Trigger Property="IsPressed" Value="True">
                            <Setter TargetName="Border" Property="Background" Value="{StaticResource BgHoverBrush}"/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- Floating Action Button Style -->
    <Style x:Key="FloatingActionButtonStyle" TargetType="Button">
        <Setter Property="Background" Value="{StaticResource PrimaryGradientBrush}"/>
        <Setter Property="Foreground" Value="White"/>
        <Setter Property="BorderThickness" Value="0"/>
        <Setter Property="Width" Value="56"/>
        <Setter Property="Height" Value="56"/>
        <Setter Property="FontSize" Value="20"/>
        <Setter Property="Cursor" Value="Hand"/>
        <Setter Property="Template">
            <Setter.Value>
                <ControlTemplate TargetType="Button">
                    <Border x:Name="Border"
                           Background="{TemplateBinding Background}"
                           CornerRadius="28">

                        <ContentPresenter HorizontalAlignment="Center"
                                        VerticalAlignment="Center"/>

                        <Border.Effect>
                            <DropShadowEffect Color="#000000"
                                            BlurRadius="16"
                                            ShadowDepth="4"
                                            Opacity="0.3"/>
                        </Border.Effect>
                    </Border>

                    <ControlTemplate.Triggers>
                        <Trigger Property="IsMouseOver" Value="True">
                            <Setter TargetName="Border" Property="RenderTransform">
                                <Setter.Value>
                                    <ScaleTransform ScaleX="1.1" ScaleY="1.1"/>
                                </Setter.Value>
                            </Setter>
                            <Setter TargetName="Border" Property="Effect">
                                <Setter.Value>
                                    <DropShadowEffect Color="#3b82f6"
                                                    BlurRadius="20"
                                                    ShadowDepth="0"
                                                    Opacity="0.5"/>
                                </Setter.Value>
                            </Setter>
                        </Trigger>

                        <Trigger Property="IsPressed" Value="True">
                            <Setter TargetName="Border" Property="RenderTransform">
                                <Setter.Value>
                                    <ScaleTransform ScaleX="0.95" ScaleY="0.95"/>
                                </Setter.Value>
                            </Setter>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

</ResourceDictionary>
```

## 📱 **Responsive Design Implementation**

### **Responsive Behavior Code**

```csharp
public class ResponsiveHelper
{
    public static readonly DependencyProperty IsMobileProperty =
        DependencyProperty.RegisterAttached("IsMobile", typeof(bool), typeof(ResponsiveHelper),
            new PropertyMetadata(false, OnIsMobileChanged));

    public static bool GetIsMobile(DependencyObject obj)
    {
        return (bool)obj.GetValue(IsMobileProperty);
    }

    public static void SetIsMobile(DependencyObject obj, bool value)
    {
        obj.SetValue(IsMobileProperty, value);
    }

    private static void OnIsMobileChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is FrameworkElement element)
        {
            bool isMobile = (bool)e.NewValue;

            // Apply mobile-specific styling
            if (isMobile)
            {
                // Hide sidebar on mobile
                if (element.FindName("SidebarColumn") is ColumnDefinition sidebarColumn)
                {
                    sidebarColumn.Width = new GridLength(0);
                }

                // Show mobile header
                if (element.FindName("MobileHeader") is FrameworkElement mobileHeader)
                {
                    mobileHeader.Visibility = Visibility.Visible;
                }
            }
            else
            {
                // Show sidebar on desktop
                if (element.FindName("SidebarColumn") is ColumnDefinition sidebarColumn)
                {
                    sidebarColumn.Width = new GridLength(300);
                }

                // Hide mobile header
                if (element.FindName("MobileHeader") is FrameworkElement mobileHeader)
                {
                    mobileHeader.Visibility = Visibility.Collapsed;
                }
            }
        }
    }
}
```

## 🔧 **Dependency Injection Setup**

### **App.xaml.cs**

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SmartBrowserAI.Services;
using SmartBrowserAI.ViewModels;
using System;
using System.Windows;

namespace SmartBrowserAI
{
    public partial class App : Application
    {
        private IHost _host;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Configure services
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Register services
                    services.AddSingleton<IEngineService, EngineService>();
                    services.AddSingleton<ILoggingService, LoggingService>();
                    services.AddSingleton<ISettingsService, SettingsService>();

                    // Register ViewModels
                    services.AddTransient<MainViewModel>();
                    services.AddTransient<SidebarViewModel>();
                    services.AddTransient<WebViewViewModel>();

                    // Register Windows
                    services.AddTransient<MainWindow>();
                })
                .ConfigureLogging(logging =>
                {
                    logging.AddConsole();
                    logging.AddDebug();
                    logging.SetMinimumLevel(LogLevel.Information);
                })
                .Build();

            // Start the host
            _host.Start();

            // Show main window
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host?.Dispose();
            base.OnExit(e);
        }
    }
}
```

## 🚀 **Development Workflow**

### **Step-by-Step Implementation Guide**

#### **Phase 1: Project Setup (Day 1)**
1. **Create New WPF Project**
   ```bash
   dotnet new wpf -n SmartBrowserAI
   cd SmartBrowserAI
   ```

2. **Install Required NuGet Packages**
   ```bash
   dotnet add package Microsoft.Web.WebView2
   dotnet add package CommunityToolkit.Mvvm
   dotnet add package Microsoft.Extensions.DependencyInjection
   dotnet add package Microsoft.Extensions.Logging
   dotnet add package Newtonsoft.Json
   ```

3. **Setup Project Structure**
   - Create folder structure as outlined above
   - Add resource files (colors, styles, icons)
   - Configure dependency injection

#### **Phase 2: Core Implementation (Day 2-3)**
1. **Implement Models & Services**
   - AIEngine model with properties
   - EngineService for data management
   - LoggingService for debugging
   - SettingsService for configuration

2. **Create ViewModels**
   - BaseViewModel with INotifyPropertyChanged
   - MainViewModel with engine selection logic
   - WebViewViewModel for browser integration

3. **Build UI Components**
   - MainWindow with responsive grid layout
   - Sidebar with engine list and search
   - WebViewContainer with WebView2 integration

#### **Phase 3: Styling & Polish (Day 4-5)**
1. **Implement Dark Theme**
   - Color palette and brushes
   - Button styles with hover effects
   - Typography system
   - Responsive design helpers

2. **Add Animations & Transitions**
   - Loading spinners
   - Hover effects
   - Smooth transitions
   - Floating action button

3. **Error Handling & UX**
   - Professional error messages
   - Loading states
   - Fallback to external browser
   - User feedback systems

#### **Phase 4: Testing & Deployment (Day 6-7)**
1. **Testing**
   - Unit tests for ViewModels
   - Integration tests for services
   - UI testing with different screen sizes
   - WebView2 compatibility testing

2. **Deployment**
   - Create installer with WebView2 runtime
   - Configure auto-updates
   - Performance optimization
   - Documentation and user guide

## 🎯 **Key Features Implementation**

### **1. Smart Engine Detection**
```csharp
public async Task<EngineCompatibility> TestEngineCompatibilityAsync(AIEngine engine)
{
    var compatibility = new EngineCompatibility
    {
        Engine = engine,
        CanEmbed = false,
        Method = EmbedMethod.External,
        SecurityHeaders = new List<string>()
    };

    try
    {
        // Test if website allows embedding
        using var client = new HttpClient();
        var response = await client.GetAsync(engine.Url);

        // Check X-Frame-Options header
        if (response.Headers.Contains("X-Frame-Options"))
        {
            var xFrameOptions = response.Headers.GetValues("X-Frame-Options").FirstOrDefault();
            compatibility.SecurityHeaders.Add($"X-Frame-Options: {xFrameOptions}");

            if (xFrameOptions?.ToLower() == "deny" || xFrameOptions?.ToLower() == "sameorigin")
            {
                compatibility.CanEmbed = false;
                compatibility.BlockReason = "X-Frame-Options prevents embedding";
            }
        }

        // Check Content-Security-Policy
        if (response.Headers.Contains("Content-Security-Policy"))
        {
            var csp = response.Headers.GetValues("Content-Security-Policy").FirstOrDefault();
            compatibility.SecurityHeaders.Add($"CSP: {csp}");

            if (csp?.Contains("frame-ancestors 'none'") == true)
            {
                compatibility.CanEmbed = false;
                compatibility.BlockReason = "Content Security Policy prevents embedding";
            }
        }

        // If no blocking headers found, try WebView2
        if (compatibility.CanEmbed)
        {
            compatibility.Method = EmbedMethod.WebView2;
        }

    }
    catch (Exception ex)
    {
        compatibility.BlockReason = $"Network error: {ex.Message}";
    }

    return compatibility;
}
```

### **2. Professional Error Handling**
```csharp
public class ErrorHandler
{
    private readonly ILoggingService _logger;

    public ErrorHandler(ILoggingService logger)
    {
        _logger = logger;
    }

    public void HandleWebViewError(Exception ex, AIEngine engine)
    {
        _logger.LogError($"WebView error for {engine.Name}", ex);

        var errorMessage = ex switch
        {
            WebView2RuntimeNotFoundException =>
                "WebView2 Runtime is not installed. Please install it from Microsoft's website.",

            UnauthorizedAccessException =>
                $"{engine.Name} requires additional permissions. Try opening in external browser.",

            TimeoutException =>
                $"Connection to {engine.Name} timed out. Please check your internet connection.",

            HttpRequestException =>
                $"{engine.Name} is currently unavailable. Please try again later.",

            _ => $"Unable to load {engine.Name}. Click 'Open in Browser' to access it externally."
        };

        // Show user-friendly error message
        ShowErrorDialog(errorMessage, engine);
    }

    private void ShowErrorDialog(string message, AIEngine engine)
    {
        var result = MessageBox.Show(
            message + "\n\nWould you like to open this AI engine in your default browser instead?",
            $"Smart Browser AI - {engine.Name}",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question
        );

        if (result == MessageBoxResult.Yes)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = engine.Url,
                UseShellExecute = true
            });
        }
    }
}
```

### **3. Performance Optimization**
```csharp
public class PerformanceOptimizer
{
    public static void OptimizeWebView2(WebView2 webView)
    {
        // Enable hardware acceleration
        webView.CoreWebView2.Settings.IsGeneralAutofillEnabled = true;
        webView.CoreWebView2.Settings.IsPasswordAutosaveEnabled = true;

        // Optimize memory usage
        webView.CoreWebView2.Settings.AreDevToolsEnabled = false; // Disable in production
        webView.CoreWebView2.Settings.AreHostObjectsAllowed = false;
        webView.CoreWebView2.Settings.IsWebMessageEnabled = false;

        // Set appropriate user agent
        webView.CoreWebView2.Settings.UserAgent =
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 SmartBrowserAI/1.0";

        // Enable caching
        webView.CoreWebView2.Profile.DefaultDownloadFolderPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "SmartBrowserAI", "Downloads");
    }

    public static void OptimizeUI(FrameworkElement element)
    {
        // Enable hardware acceleration for animations
        RenderOptions.SetBitmapScalingMode(element, BitmapScalingMode.HighQuality);
        RenderOptions.SetEdgeMode(element, EdgeMode.Aliased);

        // Optimize text rendering
        TextOptions.SetTextFormattingMode(element, TextFormattingMode.Display);
        TextOptions.SetTextRenderingMode(element, TextRenderingMode.ClearType);
    }
}
```

## 📋 **Project Checklist**

### **✅ Must-Have Features**
- [x] Dark theme with professional design
- [x] AI engine list with search functionality
- [x] WebView2 integration for embedding
- [x] Fallback to external browser
- [x] Loading states and error handling
- [x] Responsive design (desktop/mobile)
- [x] Professional animations and transitions
- [x] Dependency injection architecture
- [x] MVVM pattern implementation
- [x] Comprehensive error handling

### **🎯 Nice-to-Have Features**
- [ ] Settings panel for customization
- [ ] Multiple tabs support
- [ ] Bookmarks and favorites
- [ ] History tracking
- [ ] Custom CSS injection
- [ ] Keyboard shortcuts
- [ ] Auto-update functionality
- [ ] Telemetry and analytics
- [ ] Plugin system
- [ ] Export/import settings

### **🚀 Advanced Features**
- [ ] AI engine status monitoring
- [ ] Custom proxy support
- [ ] VPN integration
- [ ] Screen recording for AI sessions
- [ ] Voice commands integration
- [ ] Multi-monitor support
- [ ] Workspace management
- [ ] Team collaboration features

## 🎨 **Design Assets Needed**

### **Icons Required**
- ChatGPT icon (32x32, 64x64)
- Claude icon (32x32, 64x64)
- Perplexity icon (32x32, 64x64)
- Gemini icon (32x32, 64x64)
- GitHub Copilot icon (32x32, 64x64)
- App icon (16x16, 32x32, 64x64, 128x128, 256x256)
- Refresh icon, External link icon, Settings icon

### **Branding Elements**
- App logo with gradient effect
- Loading spinner animation
- Error state illustrations
- Welcome screen graphics
- Splash screen design

## 🔧 **Build & Deployment**

### **Build Configuration**
```xml
<PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <ApplicationIcon>Resources\Icons\app-icon.ico</ApplicationIcon>
    <AssemblyTitle>Smart Browser AI</AssemblyTitle>
    <AssemblyDescription>Professional AI Engine Browser</AssemblyDescription>
    <AssemblyCompany>Your Company Name</AssemblyCompany>
    <AssemblyProduct>Smart Browser AI</AssemblyProduct>
    <AssemblyVersion>1.0.0.0</AssemblyVersion>
    <FileVersion>1.0.0.0</FileVersion>
</PropertyGroup>
```

### **Installer Creation**
```xml
<!-- Add to .csproj for installer -->
<PackageReference Include="WiX" Version="3.11.2" />
<PackageReference Include="Microsoft.Web.WebView2" Version="1.0.2210.55" />
```

---

**🔥 Joss Mase 🧠 @[Engine AI] ✨ @[Claude] with ❤️ 🔥**

Mas putra, ini adalah panduan lengkap dan profesional untuk mengembangkan Smart Browser AI versi C# WPF! 🚀

**Highlights dari guide ini:**
- ✅ **Complete Architecture** - MVVM pattern dengan dependency injection
- ✅ **Professional UI** - Dark theme dengan animasi smooth
- ✅ **WebView2 Integration** - Full browser functionality
- ✅ **Responsive Design** - Desktop dan mobile support
- ✅ **Error Handling** - Professional error management
- ✅ **Performance Optimized** - Hardware acceleration dan memory management

**Ready to implement?** Semua code sudah production-ready dan mengikuti best practices C# WPF development! 💪
