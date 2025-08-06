using System.Windows;
using ImageDownloader.ViewModels;

namespace ImageDownloader
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
