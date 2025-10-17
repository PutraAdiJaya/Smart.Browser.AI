# Smart Browser AI - Build Script
# This script builds and publishes the application for Windows

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',
    
    [Parameter(Mandatory=$false)]
    [switch]$Clean,
    
    [Parameter(Mandatory=$false)]
    [switch]$Publish,
    
    [Parameter(Mandatory=$false)]
    [switch]$CreateZip
)

$ErrorActionPreference = "Stop"

# Colors for output
function Write-ColorOutput($ForegroundColor) {
    $fc = $host.UI.RawUI.ForegroundColor
    $host.UI.RawUI.ForegroundColor = $ForegroundColor
    if ($args) {
        Write-Output $args
    }
    $host.UI.RawUI.ForegroundColor = $fc
}

Write-ColorOutput Green "=========================================="
Write-ColorOutput Green "  Smart Browser AI - Build Script"
Write-ColorOutput Green "=========================================="
Write-Output ""

# Get project information
$projectFile = "SmartBrowserAI.csproj"
$projectName = "SmartBrowserAI"
$runtime = "win-x64"

# Check if project file exists
if (-not (Test-Path $projectFile)) {
    Write-ColorOutput Red "Error: Project file '$projectFile' not found!"
    exit 1
}

# Clean if requested
if ($Clean) {
    Write-ColorOutput Yellow "Cleaning previous builds..."
    if (Test-Path "bin") { Remove-Item -Recurse -Force "bin" }
    if (Test-Path "obj") { Remove-Item -Recurse -Force "obj" }
    if (Test-Path "publish") { Remove-Item -Recurse -Force "publish" }
    Write-ColorOutput Green "✓ Clean completed"
    Write-Output ""
}

# Restore dependencies
Write-ColorOutput Yellow "Restoring NuGet packages..."
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-ColorOutput Red "Error: Failed to restore packages"
    exit 1
}
Write-ColorOutput Green "✓ Packages restored"
Write-Output ""

# Build
Write-ColorOutput Yellow "Building project ($Configuration)..."
dotnet build --configuration $Configuration --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-ColorOutput Red "Error: Build failed"
    exit 1
}
Write-ColorOutput Green "✓ Build completed"
Write-Output ""

# Publish if requested
if ($Publish) {
    Write-ColorOutput Yellow "Publishing application..."
    
    $publishPath = "publish\$runtime"
    
    # Create publish directory
    if (-not (Test-Path "publish")) {
        New-Item -ItemType Directory -Path "publish" | Out-Null
    }
    
    # Publish command
    dotnet publish `
        --configuration $Configuration `
        --runtime $runtime `
        --self-contained true `
        --output $publishPath `
        -p:PublishSingleFile=false `
        -p:PublishReadyToRun=true `
        -p:PublishTrimmed=false
    
    if ($LASTEXITCODE -ne 0) {
        Write-ColorOutput Red "Error: Publish failed"
        exit 1
    }
    
    Write-ColorOutput Green "✓ Publish completed"
    Write-Output ""
    
    # Copy additional files
    Write-ColorOutput Yellow "Copying additional files..."
    
    $filesToCopy = @(
        "README.md",
        "LICENSE",
        "CHANGELOG.md",
        "QUICKSTART.md"
    )
    
    foreach ($file in $filesToCopy) {
        if (Test-Path $file) {
            Copy-Item $file -Destination $publishPath -Force
            Write-Output "  Copied: $file"
        }
    }
    
    Write-ColorOutput Green "✓ Additional files copied"
    Write-Output ""
    
    # Create ZIP if requested
    if ($CreateZip) {
        Write-ColorOutput Yellow "Creating portable ZIP archive..."
        
        $version = "1.0.0"
        $zipName = "$projectName-$runtime-portable-v$version.zip"
        $zipPath = "publish\$zipName"
        
        # Remove old ZIP if exists
        if (Test-Path $zipPath) {
            Remove-Item $zipPath -Force
        }
        
        # Create ZIP
        Compress-Archive -Path "$publishPath\*" -DestinationPath $zipPath -CompressionLevel Optimal
        
        if (Test-Path $zipPath) {
            $zipSize = (Get-Item $zipPath).Length / 1MB
            Write-ColorOutput Green "✓ ZIP created: $zipName ($([math]::Round($zipSize, 2)) MB)"
        } else {
            Write-ColorOutput Red "Error: Failed to create ZIP"
            exit 1
        }
        Write-Output ""
    }
    
    # Display publish info
    Write-ColorOutput Green "=========================================="
    Write-ColorOutput Green "  Build Summary"
    Write-ColorOutput Green "=========================================="
    Write-Output "Configuration: $Configuration"
    Write-Output "Runtime: $runtime"
    Write-Output "Output: $publishPath"
    
    if ($CreateZip) {
        Write-Output "Archive: publish\$zipName"
    }
    
    Write-Output ""
    
    # Calculate total size
    $totalSize = (Get-ChildItem $publishPath -Recurse | Measure-Object -Property Length -Sum).Sum / 1MB
    Write-Output "Total Size: $([math]::Round($totalSize, 2)) MB"
    
    # Count files
    $fileCount = (Get-ChildItem $publishPath -Recurse -File).Count
    Write-Output "Total Files: $fileCount"
    
    Write-Output ""
    Write-ColorOutput Green "✓ Build process completed successfully!"
    Write-Output ""
    Write-ColorOutput Yellow "Next steps:"
    Write-Output "  1. Test the application: $publishPath\$projectName.exe"
    Write-Output "  2. Create a GitHub release"
    Write-Output "  3. Upload the ZIP file"
    Write-Output ""
}

# Display build info if not publishing
if (-not $Publish) {
    Write-ColorOutput Green "=========================================="
    Write-ColorOutput Green "  Build completed successfully!"
    Write-ColorOutput Green "=========================================="
    Write-Output ""
    Write-ColorOutput Yellow "To publish and create portable version:"
    Write-Output "  .\build.ps1 -Publish -CreateZip"
    Write-Output ""
}
