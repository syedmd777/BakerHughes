using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MiniImageReviewApp.Models;

using OpenCvSharp;

namespace MiniImageReviewApp.Services
{
    public class ImageLoaderService
    {
        public Mat LoadImage(string path)
        {
            return Cv2.ImRead(path, ImreadModes.AnyDepth);
        }

        public ImageMetadata GetMetadata(Mat image)
        {
            double min, max;
            Cv2.MinMaxLoc(image, out min, out max);
            Scalar mean = Cv2.Mean(image);

            return new ImageMetadata
            {
                Width = image.Width,
                Height = image.Height,
                MinIntensity = (ushort)min,
                MaxIntensity = (ushort)max,
                MeanIntensity = mean.Val0
            };
        }
    }
}
