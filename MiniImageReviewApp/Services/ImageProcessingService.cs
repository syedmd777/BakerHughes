using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniImageReviewApp.Models;
using OpenCvSharp;

namespace MiniImageReviewApp.Services
{
    public class ImageProcessingService
    {
        public Mat AdjustBrightness(Mat image, int value)
        {
            Mat result = image.Clone();
            Cv2.Add(image, new Scalar(value), result);
            return result;
        }

        public Mat GaussianBlur(Mat image)
        {
            Mat result = new Mat();
            Cv2.GaussianBlur(image, result, new Size(51, 51), 0);
            return result;
        }

        public Mat Threshold(Mat image)
        {
            Mat result = new Mat();
            Cv2.Threshold(image, result, 30000, 65535, ThresholdTypes.Binary);
            return result;
        }

        public Mat ApplyGamma(Mat image, double gamma)
        {
            Mat result = image.Clone();

            for (int y = 0; y < image.Rows; y++)
            {
                for (int x = 0; x < image.Cols; x++)
                {
                    ushort pixel = image.At<ushort>(y, x);

                    double normalized = pixel / 65535.0;
                    double corrected = Math.Pow(normalized, gamma);

                    ushort newPixel = (ushort)(corrected * 65535);

                    result.Set(y, x, newPixel);
                }
            }

            return result;
        }
    }
}
