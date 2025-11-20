using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EVCharging.WPFClient.Models;
using EVCharging.WPFClient.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace EVCharging.WPFClient.ViewModels
{
    // Dùng partial để CommunityToolkit tự sinh code
    public partial class LoginViewModel : BaseViewModel // (BaseViewModel từ hướng dẫn trước)
    {
        private readonly ApiService _apiService;

        // Đổi từ Email thành Username
        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _errorMessage;

        // Sự kiện báo cho View biết khi login thành công
        public event Action OnLoginSuccess;

        public LoginViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [RelayCommand]
        private async Task Login(PasswordBox passwordBox)
        {
            IsBusy = true;
            ErrorMessage = "";
            try
            {
                // Tạo LoginDto với Username
                var loginRequest = new LoginDto
                {
                    Username = this.Username,
                    Password = passwordBox.Password
                };

                // 1. Gọi API
                var responseDto = await _apiService.LoginAsync(loginRequest);

                // API của bạn có kiểm tra EmailConfirmed, 
                // nên nếu login thành công (nhận 200 OK)
                // nghĩa là tài khoản đã hợp lệ.

                // 2. Lưu Token vào ApiService
                _apiService.SetAuthToken(responseDto.Token);

                // 3. Báo cho View biết đã thành công
                OnLoginSuccess?.Invoke();
            }
            catch (Exception ex)
            {
                // Hiển thị lỗi trả về từ API (ví dụ: "Tên đăng nhập không hợp lệ.")
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
