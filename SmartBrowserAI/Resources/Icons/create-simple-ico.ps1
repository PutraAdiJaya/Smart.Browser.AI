# PowerShell script to create a simple ICO file using .NET
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.Windows.Forms

function Create-SimpleIcon {
    param(
        [string]$OutputPath = "app-icon.ico",
        [int[]]$Sizes = @(16, 24, 32, 48, 64, 128, 256)
    )
    
    Write-Host "Creating simple ICO file..." -ForegroundColor Green
    
    # Create a simple gradient circle icon
    $bitmaps = @()
    
    foreach ($size in $Sizes) {
        Write-Host "Creating ${size}x${size} bitmap..." -ForegroundColor Cyan
        
        $bitmap = New-Object System.Drawing.Bitmap($size, $size)
        $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
        $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
        
        # Create gradient brush
        $rect = New-Object System.Drawing.Rectangle(0, 0, $size, $size)
        $color1 = [System.Drawing.Color]::FromArgb(255, 6, 182, 212)    # Cyan
        $color2 = [System.Drawing.Color]::FromArgb(255, 139, 92, 246)   # Purple
        
        $brush = New-Object System.Drawing.Drawing2D.LinearGradientBrush($rect, $color1, $color2, 45)
        
        # Draw circle
        $margin = [math]::Max(1, $size / 16)
        $circleRect = New-Object System.Drawing.Rectangle($margin, $margin, $size - 2*$margin, $size - 2*$margin)
        $graphics.FillEllipse($brush, $circleRect)
        
        # Draw inner circle (AI symbol)
        $innerSize = [math]::Max(4, $size / 4)
        $innerMargin = ($size - $innerSize) / 2
        $innerRect = New-Object System.Drawing.Rectangle($innerMargin, $innerMargin, $innerSize, $innerSize)
        $whitePen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, [math]::Max(1, $size / 32))
        $graphics.DrawEllipse($whitePen, $innerRect)
        
        # Add small dots (neural nodes) for larger sizes
        if ($size -ge 32) {
            $dotSize = [math]::Max(2, $size / 32)
            $whiteBrush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::White)
            
            $centerX = $size / 2
            $centerY = $size / 2
            $radius = $size / 3
            
            # Draw 4 dots around the center
            for ($i = 0; $i -lt 4; $i++) {
                $angle = $i * [math]::PI / 2
                $x = $centerX + $radius * [math]::Cos($angle) - $dotSize/2
                $y = $centerY + $radius * [math]::Sin($angle) - $dotSize/2
                $graphics.FillEllipse($whiteBrush, $x, $y, $dotSize, $dotSize)
            }
            
            $whiteBrush.Dispose()
        }
        
        $graphics.Dispose()
        $brush.Dispose()
        $whitePen.Dispose()
        
        $bitmaps += $bitmap
    }
    
    # Save as ICO
    try {
        $bitmaps[0].Save($OutputPath, [System.Drawing.Imaging.ImageFormat]::Icon)
        Write-Host "ICO file created successfully: $OutputPath" -ForegroundColor Green
    }
    catch {
        Write-Host "Error creating ICO: $_" -ForegroundColor Red
        
        # Alternative: Save largest bitmap as ICO
        $largest = $bitmaps | Sort-Object Width -Descending | Select-Object -First 1
        $largest.Save($OutputPath, [System.Drawing.Imaging.ImageFormat]::Icon)
        Write-Host "Created ICO from largest bitmap" -ForegroundColor Yellow
    }
    
    # Cleanup
    foreach ($bitmap in $bitmaps) {
        $bitmap.Dispose()
    }
    
    Write-Host "Done!" -ForegroundColor Green
}

# Run the function
Create-SimpleIcon -OutputPath "app-icon.ico"
