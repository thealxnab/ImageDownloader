using System.ComponentModel;
using System.Windows.Input;

namespace ImageDownloader.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ImageDownloaderViewModel Downloader1 { get; } = new();
        public ImageDownloaderViewModel Downloader2 { get; } = new();
        public ImageDownloaderViewModel Downloader3 { get; } = new();

        private int _totalProgress;
        public int TotalProgress
        {
            get => _totalProgress;
            set
            {
                if (_totalProgress != value)
                {
                    _totalProgress = value;
                    OnPropertyChanged(nameof(TotalProgress));
                }
            }
        }

        public ICommand DownloadAllCommand => new RelayCommand(_ => DownloadAll());

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            Downloader1.PropertyChanged += Downloader_PropertyChanged;
            Downloader2.PropertyChanged += Downloader_PropertyChanged;
            Downloader3.PropertyChanged += Downloader_PropertyChanged;
        }

        private void DownloadAll()
        {
            Downloader1.StartDownloadCommand.Execute(null);
            Downloader2.StartDownloadCommand.Execute(null);
            Downloader3.StartDownloadCommand.Execute(null);
        }

        private void Downloader_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImageDownloaderViewModel.Progress))
            {
                int activeCount = 0;
                int total = 0;

                if (Downloader1.IsDownloading) { total += Downloader1.Progress; activeCount++; }
                if (Downloader2.IsDownloading) { total += Downloader2.Progress; activeCount++; }
                if (Downloader3.IsDownloading) { total += Downloader3.Progress; activeCount++; }

                TotalProgress = activeCount > 0 ? total / activeCount : 0;
            }
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
