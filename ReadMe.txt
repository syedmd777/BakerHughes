# Mini Image Review App

## Tech Stack

* C#
* WPF (.NET)
* OpenCV (OpenCvSharp)
* Visual Studio 2022

## Architecture Overview

The application follows a layered design:

* UI Layer: WPF XAML + MainWindow event handlers
* Service Layer: File loading, saving, validation
* Processing Layer: Image processing operations

This separation improves maintainability and testability.

## Implemented Features

* Load 16-bit grayscale TIFF image
* Display original and processed images
* Display metadata:

  * Width
  * Height
  * Min intensity
  * Max intensity
  * Mean intensity
  * Bit depth
* Image operations:

  * Brightness / Window-Level adjustment
  * Gamma correction
  * Gaussian blur
  * Thresholding
* Save processed output as PNG/TIFF
* Responsive UI using async/await

## Assumptions

* Input images are 16-bit grayscale TIFF files
* Display conversion uses 8-bit rendering for WPF visualization

## Trade-offs

* CPU processing used instead of GPU acceleration
* Gamma correction implemented using pixel iteration for readability
* PNG export may reduce bit depth depending on viewer

## Build & Run Steps

1. Open solution in Visual Studio
2. Restore NuGet packages
3. Build solution
4. Run the WPF application
5. Load a TIFF image and apply processing operations

## Performance Notes

Large images (4000×4000) may introduce bottlenecks in:

* Memory usage
* Pixel-by-pixel operations
* Display conversion

Potential optimizations:

* Parallel processing
* Lookup tables for gamma
* GPU acceleration
* Reduced cloning
* Slider debounce


## Performance Notes (Bonus)

For larger images such as 4000×4000 16-bit grayscale TIFFs, the main performance bottlenecks are:

### 1. Memory Usage

A single 4000×4000 16-bit image requires approximately 32 MB of memory. Keeping original, processed, and temporary buffers can significantly increase memory usage.

### 2. Pixel-by-Pixel Operations

Operations such as gamma correction implemented using nested loops are CPU intensive because every pixel must be processed individually.

### 3. Repeated Format Conversion

The application converts 16-bit images to 8-bit for WPF display. Frequent conversions after every slider movement can slow UI updates.

### Possible Optimizations

* Use multi-threading (`Task.Run`, `Parallel.For`) for CPU-heavy processing.
* Process only changed regions (ROI) instead of the full image when possible.
* Use lookup tables (LUT) for gamma correction to avoid repeated power calculations.
* Reduce unnecessary image cloning to lower memory allocations.
* Use GPU acceleration (OpenCV CUDA / DirectCompute) for large-scale filtering.
* Debounce slider events so processing runs only after the user stops dragging.

### Trade-off

This implementation prioritizes readability and maintainability over maximum performance, which is suitable for interview demonstration and moderate image sizes.
