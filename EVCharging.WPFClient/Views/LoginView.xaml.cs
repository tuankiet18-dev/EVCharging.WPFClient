// LoginView.xaml.cs
using EVCharging.WPFClient.ViewModels; // <-- THÊM DÒNG NÀY
using System.Windows; // <-- Dòng này có thể đã có sẵn

namespace EVCharging.WPFClient.Views
{
    public partial class LoginView : Window
    {
        // Thêm một trường private để giữ ViewModel
        private readonly LoginViewModel _viewModel;

        // THAY ĐỔI CONSTRUCTOR (HÀM DỰNG)
        // Thay vì "public LoginView()"
        public LoginView(LoginViewModel viewModel) // <-- ViewModel được tiêm vào đây
        {
            InitializeComponent();

            _viewModel = viewModel;

            // !! Đây là dòng quan trọng nhất !!
            // Nó kết nối View (XAML) với ViewModel (C#)
            this.DataContext = _viewModel;

            // Đăng ký lắng nghe sự kiện thành công từ ViewModel
            _viewModel.OnLoginSuccess += ViewModel_OnLoginSuccess;
        }

        // Hàm này sẽ được gọi khi ViewModel báo đăng nhập thành công
        private void ViewModel_OnLoginSuccess()
        {
            // Gọi hàm static trong App để mở MainWindow
            App.ShowMainWindow();

            // Đóng cửa sổ Login
            this.Close();
        }
    }
}