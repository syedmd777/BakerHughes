using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniImageReviewApp.Models
{
    public class ImageMetadata
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public ushort MinIntensity { get; set; }
        public ushort MaxIntensity { get; set; }
        public double MeanIntensity { get; set; }
    }
}
