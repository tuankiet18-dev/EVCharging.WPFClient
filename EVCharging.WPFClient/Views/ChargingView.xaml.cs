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

namespace EVCharging.WPFClient.Views
{
    /// <summary>
    /// Interaction logic for ChargingView.xaml
    /// </summary>
    public partial class ChargingView : Window
    {
        public ChargingView(ChargingViewModel viewModel)
        {
            InitializeComponent();

            //Kết nối View với ViewModel
            this.DataContext = viewModel;
        }
    }
}
