# Smart Browser AI Icons

This folder contains the application icons for Smart Browser AI.

## Files:

### SVG Icons (Vector)
- `app-icon.svg` - Detailed version with neural network design
- `app-icon-simple.svg` - Simplified version for better scaling

### XAML Icons (WPF)
- `AppIcon.xaml` - WPF DrawingImage resources for use in XAML

### Scripts
- `create-icon.ps1` - PowerShell script to convert SVG to ICO (requires Inkscape)

## Design Elements:

### Colors (Aurora Gradient Theme):
- Primary: `#06B6D4` (Cyan) → `#3B82F6` (Blue) → `#8B5CF6` (Purple) → `#A855F7` (Violet)
- Accent: White with opacity variations
- Background: Radial gradient from center

### Symbols:
- **Circle**: Represents completeness and AI intelligence
- **Neural Network**: Brain-like connections showing AI capabilities
- **Browser Window**: Small browser symbol indicating web functionality
- **Nodes**: Neural connection points

### Sizes:
- Main icon: 256x256px
- Small icon: 32x32px (for taskbar)
- Floating icon: 42x42px

## Usage:

### In WPF XAML:
```xml
Icon="{StaticResource AppIcon}"        <!-- Main window -->
Icon="{StaticResource AppIconSmall}"   <!-- Small/floating windows -->
```

### Creating ICO file:
1. Install Inkscape
2. Run `create-icon.ps1` in PowerShell
3. Use ImageMagick or online tool to combine PNG files into ICO

### Alternative ICO Creation:
- Use online converters like convertio.co or cloudconvert.com
- Upload `app-icon-simple.svg`
- Convert to ICO with multiple sizes (16, 24, 32, 48, 64, 128, 256)

## Professional Design Features:
- ✅ Elegant circular design
- ✅ Professional gradient colors matching app theme
- ✅ AI/Neural network symbolism
- ✅ Browser integration symbol
- ✅ Scalable vector format
- ✅ Multiple size variants
- ✅ Drop shadow and glow effects
- ✅ High contrast for visibility
