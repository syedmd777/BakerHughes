using OpenCvSharp;

namespace MiniImageReviewApp.Services
{
    public class SaveService
    {
        public void SaveImage(Mat image, string path)
        {
            Cv2.ImWrite(path, image);
        }
    }
}
