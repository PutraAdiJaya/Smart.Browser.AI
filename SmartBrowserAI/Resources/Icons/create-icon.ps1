# PowerShell script to create ICO file from SVG
# Requires Inkscape to be installed

$svgFile = "app-icon-simple.svg"
$icoFile = "app-icon.ico"

# Check if Inkscape is available
$inkscapePath = Get-Command inkscape -ErrorAction SilentlyContinue

if (-not $inkscapePath) {
    Write-Host "Inkscape not found. Please install Inkscape to convert SVG to ICO." -ForegroundColor Red
    Write-Host "Alternative: Use online converter or image editing software." -ForegroundColor Yellow
    exit 1
}

# Create different sizes for ICO
$sizes = @(16, 24, 32, 48, 64, 128, 256)

Write-Host "Converting SVG to PNG files..." -ForegroundColor Green

foreach ($size in $sizes) {
    $pngFile = "app-icon-$size.png"
    & inkscape --export-type=png --export-filename=$pngFile --export-width=$size --export-height=$size $svgFile
    Write-Host "Created: $pngFile" -ForegroundColor Cyan
}

Write-Host "PNG files created. Use ImageMagick or online tool to combine into ICO file." -ForegroundColor Green
Write-Host "Command example: magick app-icon-*.png app-icon.ico" -ForegroundColor Yellow
