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

namespace EVCharging.WPFClient.ViewModels
{
    public partial class ReceiptHistoryViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;

        // 1. Danh sách biên lai (để hiện bên trái)
        public ObservableCollection<ReceiptDto> Receipts { get; } = new();

        // Item đang chọn bên trái (chỉ dùng để kích hoạt sự kiện đổi)
        private ReceiptDto _selectedSummary;
        public ReceiptDto SelectedSummary
        {
            get => _selectedSummary;
            set
            {
                if (SetProperty(ref _selectedSummary, value))
                {
                    // Khi chọn item mới -> Gọi hàm tải chi tiết ngay
                    if (value != null) LoadDetail(value.Id);
                }
            }
        }

        // 2. Biên lai đang được chọn (để hiện bên phải)
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsReceiptSelected))] // Để ẩn hiện khung chi tiết
        [NotifyPropertyChangedFor(nameof(IsNotReceiptSelected))]
        private ReceiptDetailDto _selectedReceiptDetail;

        // Biến phụ trợ: Kiểm tra xem có đang chọn cái nào không
        public bool IsReceiptSelected => SelectedReceiptDetail != null;
        public bool IsNotReceiptSelected => SelectedReceiptDetail == null;

        public ReceiptHistoryViewModel(ApiService apiService)
        {
            _apiService = apiService;
            LoadHistoryCommand.Execute(null); // Tự động tải khi mở
        }

        [RelayCommand]
        private async Task LoadHistory()
        {
            IsBusy = true;
            try
            {
                var list = await _apiService.GetReceiptHistoryAsync();
                Receipts.Clear();
                // Sắp xếp mới nhất lên đầu
                foreach (var item in list.OrderByDescending(x => x.Id))
                {
                    Receipts.Add(item);
                }
            }
            catch (Exception ex)
            {
                // 3. QUAN TRỌNG: Hiện lỗi nếu có (ví dụ 404 Not Found)
                System.Windows.MessageBox.Show($"Lỗi tải lịch sử: {ex.Message}", "Lỗi");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async void LoadDetail(int id)
        {
            IsBusy = true;
            try
            {
                SelectedReceiptDetail = await _apiService.GetReceiptDetailAsync(id);
            }
            catch
            {
                // Xử lý lỗi nếu cần
            }
            finally { IsBusy = false; }
        }
    }
}
