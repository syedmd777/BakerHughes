using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OpenCvSharp;
using System.ComponentModel;

namespace MiniImageReviewApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private Mat _original;
        private Mat _processed;

        public Mat Original
        {
            get => _original;
            set
            {
                _original = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(Original)));
            }
        }

        public Mat Processed
        {
            get => _processed;
            set
            {
                _processed = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(Processed)));
            }
        }
    }
}
