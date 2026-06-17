using MiniImageReviewApp.Services;
using OpenCvSharp;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
//using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using MiniImageReviewApp.Models;

namespace MiniImageReviewApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        originalMat = null;
        processedMat = null;
    }

    private Mat? originalMat;
    private Mat? processedMat;

    private ImageLoaderService loader = new();
    private ImageProcessingService processor = new();

    private async void OpenButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Filter = "Image Files|*.tif;*.tiff;*.png;*.jpg"
        };

        if (dialog.ShowDialog() != true)
            return;

        try
        {
            string path = dialog.FileName;
            await Task.Run(() =>
            {
                originalMat = loader.LoadImage(path);

                if (originalMat == null || originalMat.Empty())
                {
                    throw new Exception("Invalid image");
                }

                processedMat = originalMat.Clone();
            });

            Mat displayMat = new Mat();
            originalMat?.ConvertTo(displayMat, MatType.CV_8U, 255.0 / 65535.0);

            OriginalImage.Source =
                OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(displayMat);

            ProcessedImage.Source =
                OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(displayMat);

            UpdateMetadata();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load image: {ex.Message}");
        }
    }

    private void UpdateMetadata()
    {
        if (originalMat == null)
        {
            MessageBox.Show("No image loaded");
            return;
        }
        ImageMetadata metadata = loader.GetMetadata(originalMat);

        MetadataText.Text =
            $"Width: {metadata.Width}\n" +
            $"Height: {metadata.Height}\n" +
            $"Min: {metadata.MinIntensity}\n" +
            $"Max: {metadata.MaxIntensity}\n" +
            $"Mean: {metadata.MeanIntensity:F2}\n" +
            $"Bit Depth: 16-bit";
    }

    //private void OpenButton_Click(object sender, RoutedEventArgs e)
    //{
    //    OpenFileDialog dialog = new OpenFileDialog();
    //    dialog.Filter = "Image Files|*.tif;*.tiff;*.png;*.jpg";

    //    bool? result = dialog.ShowDialog();

    //    if (result == true)
    //    {
    //        // load image here
    //        ImageLoaderService imageLoaderService = new ImageLoaderService();
    //        string path = dialog.FileName;
    //        try
    //        {
    //            originalMat = loader.LoadImage(path); //(@"C:\Users\syedm\Downloads\SampleImage1.tif");
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show(ex.Message);
    //        }
    //    }

    //    if (originalMat.Empty())
    //    {
    //        MessageBox.Show("Image not found!");
    //        return;
    //    }

    //    processedMat = originalMat.Clone();

    //    Mat displayMat = new Mat();
    //    originalMat.ConvertTo(displayMat, MatType.CV_8U, 255.0 / 65535.0);

    //    OriginalImage.Source =
    //        OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(displayMat);

    //    ProcessedImage.Source =
    //        OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(displayMat);

    //    double min, max;
    //    Cv2.MinMaxLoc(originalMat, out min, out max);
    //    Scalar mean = Cv2.Mean(originalMat);

    //    MetadataText.Text =
    //        $"Width: {originalMat.Width}\n" +
    //        $"Height: {originalMat.Height}\n" +
    //        $"Min: {min}\n" +
    //        $"Max: {max}\n" +
    //        $"Mean: {mean.Val0:F2}\n" +
    //        $"Bit Depth: 16-bit";
    //}

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        if (originalMat == null)
            return;

        processedMat = originalMat.Clone();

        BrightnessSlider.Value = 0;
        GammaSlider.Value = 100;   // 100 = gamma 1.0

        RefreshProcessedImage();
    }

    private void BrightnessSlider_ValueChanged(
    object sender,
    RoutedPropertyChangedEventArgs<double> e)
    {
        if (originalMat == null)
            return;

        processedMat = processor.AdjustBrightness(
            originalMat,
            (int)BrightnessSlider.Value
        );

        //Mat displayMat = new Mat();
        //processedMat.ConvertTo(displayMat, MatType.CV_8U, 255.0 / 65535.0);

        //ProcessedImage.Source =
        //OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(displayMat);
        RefreshProcessedImage();
    }

    private async void GaussianButton_Click(object sender, RoutedEventArgs e)
    {
        if (originalMat == null) return;

        processedMat = await Task.Run(() =>
        {
            return processor.GaussianBlur(originalMat);
        });
        RefreshProcessedImage();
    }

    private void ThresholdButton_Click(object sender, RoutedEventArgs e)
    {
        if (originalMat == null) return;

        processedMat = processor.Threshold(originalMat);
        RefreshProcessedImage();
    }

    private void GammaSlider_ValueChanged(
    object sender,
    RoutedPropertyChangedEventArgs<double> e)
    {
        if (originalMat == null) return;

        double gamma = GammaSlider.Value / 100.0;
        processedMat = processor.ApplyGamma(originalMat, gamma);
        RefreshProcessedImage();
    }

    private void RefreshProcessedImage()
    {
        if (processedMat == null)
            return;

        Mat displayMat = new Mat();
        processedMat.ConvertTo(displayMat, MatType.CV_8U, 255.0 / 65535.0);

        ProcessedImage.Source =
            OpenCvSharp.WpfExtensions.BitmapSourceConverter.ToBitmapSource(displayMat);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
{
    if (processedMat == null)
    {
        MessageBox.Show("No processed image to save.");
        return;
    }

    SaveFileDialog saveDialog = new SaveFileDialog();
    saveDialog.Filter = "PNG Image (*.png)|*.png|TIFF Image (*.tif)|*.tif";
    saveDialog.DefaultExt = ".png";

    bool? result = saveDialog.ShowDialog();

    if (result == true)
    {
            try
            {
                Cv2.ImWrite(saveDialog.FileName, processedMat);
                MessageBox.Show("Image saved successfully!");
            }
            catch
            {
                MessageBox.Show("Failed to save image.");
            }
    }
}
}