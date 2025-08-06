using System;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ImageDownloader.ViewModels
{
    public class ImageDownloaderViewModel : INotifyPropertyChanged
    {
        private static readonly HttpClient _httpClient = new();

        private CancellationTokenSource? _cts;

        private string _imageUrl = string.Empty;
        public string ImageUrl
        {
            get => _imageUrl;
            set
            {
                if (_imageUrl != value)
                {
                    _imageUrl = value;
                    OnPropertyChanged(nameof(ImageUrl));
                }
            }
        }

        private BitmapImage? _image;
        public BitmapImage? Image
        {
            get => _image;
            set
            {
                if (_image != value)
                {
                    _image = value;
                    OnPropertyChanged(nameof(Image));
                }
            }
        }

        private int _progress;
        public int Progress
        {
            get => _progress;
            set
            {
                if (_progress != value)
                {
                    _progress = value;
                    OnPropertyChanged(nameof(Progress));
                }
            }
        }

        private bool _isDownloading;
        public bool IsDownloading
        {
            get => _isDownloading;
            set
            {
                if (_isDownloading != value)
                {
                    _isDownloading = value;
                    OnPropertyChanged(nameof(IsDownloading));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public ICommand StartDownloadCommand => new RelayCommand(async _ => await StartDownloadAsync(), _ => !IsDownloading && Uri.IsWellFormedUriString(ImageUrl, UriKind.Absolute));
        public ICommand StopDownloadCommand => new RelayCommand(_ => StopDownload(), _ => IsDownloading);

        public event PropertyChangedEventHandler? PropertyChanged;

        private async Task StartDownloadAsync()
        {
            if (IsDownloading) return;

            try
            {
                IsDownloading = true;
                Progress = 0;
                _cts = new CancellationTokenSource();

                using var response = await _httpClient.GetAsync(ImageUrl, HttpCompletionOption.ResponseHeadersRead, _cts.Token);
                response.EnsureSuccessStatusCode();

                var totalBytes = response.Content.Headers.ContentLength ?? -1L;
                var receivedBytes = 0L;
                var buffer = new byte[8192];

                using var stream = await response.Content.ReadAsStreamAsync(_cts.Token);
                using var ms = new MemoryStream();

                int read;
                while ((read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length), _cts.Token)) > 0)
                {
                    await ms.WriteAsync(buffer.AsMemory(0, read), _cts.Token);
                    receivedBytes += read;

                    if (totalBytes > 0)
                    {
                        Progress = (int)(receivedBytes * 100 / totalBytes);
                    }
                }

                ms.Seek(0, SeekOrigin.Begin);

                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = ms;
                bitmap.EndInit();
                bitmap.Freeze();

                Image = bitmap;
            }
            catch (OperationCanceledException)
            {
                // отмена
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
            }
            finally
            {
                IsDownloading = false;
            }
        }

        private void StopDownload()
        {
            _cts?.Cancel();
            IsDownloading = false;
        }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
