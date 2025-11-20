using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EVCharging.WPFClient.Models;
using EVCharging.WPFClient.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace EVCharging.WPFClient.ViewModels
{
    public partial class CreateReservationViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        // DANH SÁCH XE (để bind vào ComboBox)
        public ObservableCollection<VehicleResponseDto> Vehicles { get; } = new();

        // XE ĐƯỢC CHỌN (thay vì nhập ID)
        [ObservableProperty]
        private VehicleResponseDto _selectedVehicle;

        // Các trường dữ liệu trên màn hình
        [ObservableProperty] private int _vehicleId;
        [ObservableProperty] private int _postId;
        [ObservableProperty] private DateTime _selectedDate = DateTime.Now;
        [ObservableProperty] private int _selectedHour; // Mặc định 8h sáng
        [ObservableProperty] private int _slotCount = 1; // Mặc định 1 tiếng

        public CreateReservationViewModel(ApiService apiService)
        {
            _apiService = apiService;
            // Tự động tải danh sách xe khi ViewModel được tạo
            LoadVehiclesCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadVehicles()
        {
            var vehicleList = await _apiService.GetMyVehiclesAsync();
            Vehicles.Clear();
            foreach (var v in vehicleList)
            {
                Vehicles.Add(v);
            }

            // Tự động chọn xe đầu tiên nếu có
            if (Vehicles.Count > 0)
            {
                SelectedVehicle = Vehicles[0];
            }
        }

        [RelayCommand]
        private async Task SubmitReservation()
        {
            IsBusy = true;
            try
            {
                // Tạo ngày giờ start từ Date và Hour user chọn
                var startTime = new DateTime(SelectedDate.Year, SelectedDate.Month, SelectedDate.Day, SelectedHour, 0, 0);

                var dto = new CreateReservationDto
                {
                    VehicleId = VehicleId,
                    ChargingPostId = PostId,
                    TimeSlotStart = startTime,
                    SlotCount = SlotCount
                };

                var result = await _apiService.CreateReservationAsync(dto);

                MessageBox.Show($"Đặt chỗ thành công! Mã: {result.Id}", "Thông báo");

                // (Ở đây bạn có thể đóng cửa sổ này hoặc reset form)
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi đặt chỗ", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
