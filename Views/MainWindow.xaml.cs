using System.Windows;
using CoworkingIS.ViewModels;

namespace CoworkingIS.Views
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