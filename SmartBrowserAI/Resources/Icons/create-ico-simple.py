#!/usr/bin/env python3
"""
Simple script to create ICO file from SVG using Python PIL
Requires: pip install pillow cairosvg
"""

import os
from PIL import Image
import cairosvg
import io

def svg_to_ico(svg_file, ico_file, sizes=[16, 24, 32, 48, 64, 128, 256]):
    """Convert SVG to ICO with multiple sizes"""
    
    # Read SVG content
    with open(svg_file, 'r', encoding='utf-8') as f:
        svg_content = f.read()
    
    images = []
    
    for size in sizes:
        # Convert SVG to PNG bytes
        png_bytes = cairosvg.svg2png(
            bytestring=svg_content.encode('utf-8'),
            output_width=size,
            output_height=size
        )
        
        # Create PIL Image from PNG bytes
        img = Image.open(io.BytesIO(png_bytes))
        images.append(img)
        print(f"Created {size}x{size} image")
    
    # Save as ICO
    images[0].save(ico_file, format='ICO', sizes=[(img.width, img.height) for img in images])
    print(f"ICO file created: {ico_file}")

if __name__ == "__main__":
    svg_file = "app-icon-simple.svg"
    ico_file = "app-icon.ico"
    
    if not os.path.exists(svg_file):
        print(f"Error: {svg_file} not found!")
        exit(1)
    
    try:
        svg_to_ico(svg_file, ico_file)
        print("Success! ICO file created.")
    except ImportError as e:
        print("Error: Required packages not installed.")
        print("Please run: pip install pillow cairosvg")
    except Exception as e:
        print(f"Error: {e}")
