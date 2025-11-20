// App.xaml.cs
using EVCharging.WPFClient.Views;
using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.Hosting;

// THÊM 3 DÒNG SAU VÀO
using Microsoft.Extensions.DependencyInjection; // Sửa lỗi CS1061 (AddSingleton, GetRequiredService)
using EVCharging.WPFClient.Services;         // Sửa lỗi CS0246 (ApiService)
using EVCharging.WPFClient.ViewModels;     // Sửa lỗi CS0246 (LoginViewModel, MainViewModel)

namespace EVCharging.WPFClient
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static IHost _host;

        public App()
        {
            // Cấu hình Host (bộ chứa DI)
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // === ĐĂNG KÝ CÁC DỊCH VỤ ===

                    // Đăng ký ApiService là "Singleton"
                    services.AddSingleton<ApiService>(); // Dòng này sẽ hết lỗi

                    // Đăng ký ViewModels
                    services.AddTransient<LoginViewModel>(); // Dòng này sẽ hết lỗi
                    services.AddTransient<MainViewModel>();

                    // Đăng ký Views
                    services.AddTransient<LoginView>();
                    services.AddTransient<MainWindow>();

                    services.AddTransient<CreateReservationViewModel>();
                    services.AddTransient<CreateReservationView>();

                    services.AddTransient<ChargingViewModel>();
                    services.AddTransient<ChargingView>();

                    services.AddTransient<ReceiptHistoryViewModel>();
                    services.AddTransient<ReceiptHistoryView>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            try
            {
                await _host.StartAsync();

                var loginView = _host.Services.GetRequiredService<LoginView>();

                // Gán LoginView làm cửa sổ chính
                Application.Current.MainWindow = loginView;

                loginView.Show();

                base.OnStartup(e);
            }
            catch (Exception ex)
            {
                // Nếu có bất kỳ lỗi nào khi khởi động, nó sẽ hiện ở đây
                MessageBox.Show($"Đã xảy ra lỗi nghiêm trọng khi khởi động: {ex.Message}\n\nChi tiết: {ex.StackTrace}",
                                "Lỗi Khởi Động",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);

                // Tắt ứng dụng
                Application.Current.Shutdown();
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            base.OnExit(e);
        }

        // Tạo hàm này để chuyển cửa sổ
        public static void ShowMainWindow()
        {
            var mainWindow = _host.Services.GetRequiredService<MainWindow>(); // Dòng này sẽ hết lỗi
            mainWindow.Show();
        }
    }
}