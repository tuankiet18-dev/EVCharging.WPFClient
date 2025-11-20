// ViewModels/MainViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EVCharging.WPFClient.Models;
using EVCharging.WPFClient.Services; // Cần dùng ApiService
using EVCharging.WPFClient.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.ViewModels
{
    // Kế thừa từ BaseViewModel giống như LoginViewModel
    public partial class MainViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly IServiceProvider _serviceProvider;

        // 1. Danh sách hiển thị trên UI
        public ObservableCollection<ReservationResponseDto> Reservations { get; } = new();

        // Constructor (hàm dựng) này sẽ nhận ApiService
        // mà App.xaml.cs "tiêm" vào
        public MainViewModel(ApiService apiService, IServiceProvider serviceProvider)
        {
            _apiService = apiService;
            _serviceProvider = serviceProvider;
            LoadUpcomingReservationsCommand.Execute(null);
        }

        // 2. Hàm tải dữ liệu từ API
        [RelayCommand]
        private async Task LoadUpcomingReservations()
        {
            IsBusy = true;
            try
            {
                var list = await _apiService.GetUpcomingReservationsAsync();
                Reservations.Clear();
                foreach (var item in list)
                {
                    Reservations.Add(item);
                }
            }
            catch (Exception ex)
            {
                // Log lỗi hoặc hiện thông báo nếu cần
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Tạo lệnh mở cửa sổ đặt chỗ
        [RelayCommand]
        private void OpenCreateReservation()
        {
            // 1. Lấy cửa sổ từ DI Container (Nó sẽ tự động tạo ViewModel cho cửa sổ đó)
            var reservationWindow = _serviceProvider.GetRequiredService<CreateReservationView>();

            // 2. Hiển thị cửa sổ dưới dạng Dialog (Cửa sổ con)
            // ShowDialog() sẽ dừng code ở đây cho đến khi cửa sổ con đóng lại
            bool? result = reservationWindow.ShowDialog();

            // 3. SAU KHI ĐÓNG CỬA SỔ -> TẢI LẠI DANH SÁCH NGAY LẬP TỨC
            LoadUpcomingReservationsCommand.Execute(null);
        }

        [RelayCommand]
        private void OpenCharging()
        {
            // 1. Lấy cửa sổ Sạc từ DI
            var chargingWindow = _serviceProvider.GetRequiredService<ChargingView>();

            // 2. Hiển thị cửa sổ (Dùng Show() để có thể vừa sạc vừa xem lịch, 
            // hoặc ShowDialog() để bắt buộc đóng cửa sổ sạc mới được làm việc khác)
            chargingWindow.Show();
        }

        [RelayCommand]
        private void OpenHistory()
        {
            // 1. Lấy cửa sổ Lịch sử từ DI
            var historyWindow = _serviceProvider.GetRequiredService<ReceiptHistoryView>();
            // 2. Hiển thị
            historyWindow.Show();
        }
    }
}