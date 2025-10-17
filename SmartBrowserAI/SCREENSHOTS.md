# 📸 Screenshots & Preview Images

This document provides guidance for creating and adding screenshots to the project.

## 🎯 Required Screenshots

### 1. Main Application Window
**Filename**: `Assets/screenshot-main.png`  
**Description**: Full application window showing:
- Sidebar with AI engines list
- Category filter dropdown
- Search box
- WebView with an AI engine loaded
- Modern dark theme UI

**Recommended Size**: 1920x1080 or 1280x720

### 2. Floating Toggle Window
**Filename**: `Assets/screenshot-floating.png`  
**Description**: The floating toggle button in action

**Recommended Size**: 400x300

### 3. Category Filter
**Filename**: `Assets/screenshot-categories.png`  
**Description**: Category dropdown expanded showing all categories

**Recommended Size**: 800x600

### 4. Engine List
**Filename**: `Assets/screenshot-engines.png`  
**Description**: Close-up of the engine list with icons and descriptions

**Recommended Size**: 600x800

## 📝 How to Create Screenshots

### Using Windows Snipping Tool
1. Open Smart Browser AI
2. Press `Win + Shift + S`
3. Select area to capture
4. Save to `Assets/` folder

### Using Windows Game Bar
1. Open Smart Browser AI
2. Press `Win + G`
3. Click camera icon
4. Screenshots saved to `Videos/Captures/`
5. Move to `Assets/` folder

### Using Third-Party Tools
- **ShareX** (Recommended): https://getsharex.com/
- **Greenshot**: https://getgreenshot.org/
- **Lightshot**: https://app.prntscr.com/

## 🎨 Screenshot Guidelines

### Quality
- **Resolution**: Minimum 1280x720
- **Format**: PNG (preferred) or JPG
- **File Size**: Keep under 2MB per image

### Content
- Show the application in action
- Use real AI engines (ChatGPT, Claude, etc.)
- Ensure UI is clean and professional
- No personal information visible

### Editing
- Add subtle drop shadow if needed
- Crop to relevant area
- Maintain aspect ratio
- Optimize file size

## 📋 Screenshot Checklist

Before adding screenshots to README:
- [ ] Images are clear and high quality
- [ ] No personal information visible
- [ ] File sizes are optimized
- [ ] Images are in Assets/ folder
- [ ] Filenames are descriptive
- [ ] Images show key features

## 🖼️ Adding to README

### Markdown Syntax
```markdown
![Smart Browser AI](Assets/screenshot-main.png)
```

### With Link
```markdown
[![Smart Browser AI](Assets/screenshot-main.png)](https://github.com/yourusername/SmartBrowserAI)
```

### Multiple Images
```markdown
## Screenshots

### Main Window
![Main Window](Assets/screenshot-main.png)

### Floating Toggle
![Floating Toggle](Assets/screenshot-floating.png)

### Category Filter
![Category Filter](Assets/screenshot-categories.png)
```

## 🎬 Creating a Demo GIF

### Tools
- **ScreenToGif**: https://www.screentogif.com/
- **LICEcap**: https://www.cockos.com/licecap/
- **Gifski**: https://gif.ski/

### Guidelines
- **Duration**: 10-30 seconds
- **File Size**: Under 10MB
- **FPS**: 15-20 fps
- **Resolution**: 1280x720 or smaller

### What to Show
1. Opening the application
2. Selecting different AI engines
3. Using search functionality
4. Category filtering
5. Floating toggle in action

### Example GIF Markdown
```markdown
![Demo](Assets/demo.gif)
```

## 📊 Image Optimization

### Tools
- **TinyPNG**: https://tinypng.com/
- **ImageOptim**: https://imageoptim.com/
- **Squoosh**: https://squoosh.app/

### Commands
```bash
# Using ImageMagick
magick convert input.png -quality 85 -resize 1920x1080 output.png

# Using pngquant
pngquant --quality=65-80 input.png
```

## 🎯 Current Status

### Available Images
- ✅ `Assets/app-icon.ico` - Application icon
- ✅ `Assets/app.ico` - Alternative icon
- ✅ `Assets/app.png` - PNG icon

### Needed Images
- ⏳ Main application screenshot
- ⏳ Floating toggle screenshot
- ⏳ Category filter screenshot
- ⏳ Demo GIF (optional)

## 📝 Notes

- Screenshots should be taken on a clean Windows installation
- Use the default dark theme
- Ensure all UI elements are visible
- Test images in both light and dark GitHub themes
- Consider adding alt text for accessibility

---

**Once screenshots are ready, update README.md with the new images!**
