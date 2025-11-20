using EVCharging.WPFClient.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EVCharging.WPFClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        // THAY ĐỔI CONSTRUCTOR (HÀM DỰNG)
        // Thay "public MainWindow()" bằng:
        public MainWindow(MainViewModel viewModel) // <-- Nhận ViewModel
        {
            InitializeComponent();

            _viewModel = viewModel;

            // Gán DataContext để XAML có thể binding
            this.DataContext = _viewModel;
        }
    }
}
