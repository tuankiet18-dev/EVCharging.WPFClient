using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EVCharging.WPFClient.Models;
using EVCharging.WPFClient.Services;
using EVCharging.WPFClient.Views;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace EVCharging.WPFClient.ViewModels
{
    public partial class ChargingViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly IServiceProvider _serviceProvider;
        private HubConnection _hubConnection;
        private int _currentSessionId;

        // Lưu thông tin để Resume (Start lại)
        private int _lastPostId;
        private int? _lastReservationId;
        private int? _lastVehicleId;

        // === TRẠNG THÁI GIAO DIỆN ===
        [ObservableProperty] private bool _isScanning = true;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsSessionActive))]
        private bool _isCharging = false;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsSessionActive))]
        private bool _isPaused = false;

        public bool IsSessionActive => IsCharging || IsPaused;

        [ObservableProperty] private string _statusMessage;
        [ObservableProperty] private string _postIdInput;

        // Dữ liệu hiển thị
        [ObservableProperty] private double _batteryPercentage;
        [ObservableProperty] private double _energyConsumed;
        [ObservableProperty] private decimal _cost;
        [ObservableProperty] private string _timeRemaining;

        public ChargingViewModel(ApiService apiService, IServiceProvider serviceProvider)
        {
            _apiService = apiService;
            _serviceProvider = serviceProvider;
            // Khởi tạo SignalR ngay khi vào màn hình (nhưng chưa start)
            InitializeSignalR();
        }

        // --- 1. KHỞI TẠO SIGNALR (Chỉ làm 1 lần) ---
        private void InitializeSignalR()
        {
            string hubUrl = "https://localhost:5001/hubs/charging";

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hubUrl, opts =>
                {
                    opts.HttpMessageHandlerFactory = (message) =>
                    {
                        if (message is System.Net.Http.HttpClientHandler clientHandler)
                            clientHandler.ServerCertificateCustomValidationCallback +=
                                (sender, certificate, chain, sslPolicyErrors) => { return true; };
                        return message;
                    };
                })
                .WithAutomaticReconnect()
                .Build();

            // Đăng ký lắng nghe sự kiện
            _hubConnection.On<SessionUpdateDto>("ReceiveEnergyUpdate", (data) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    BatteryPercentage = data.BatteryPercentage;
                    EnergyConsumed = data.EnergyConsumed;
                    Cost = data.Cost;

                    var t = TimeSpan.FromSeconds(data.TimeRemainTotalSeconds);
                    TimeRemaining = $"{t.Hours:D2}:{t.Minutes:D2}:{t.Seconds:D2}";
                });
            });

            _hubConnection.On<int, object>("ReceiveSessionStopped", (id, status) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // Khi Server báo đã dừng -> Chuyển sang giao diện Tạm Dừng
                    StatusMessage = "Đã tạm dừng sạc.";
                    IsCharging = false;
                    IsPaused = true;
                });
            });

            _hubConnection.On<int, object>("ReceiveSessionCompleted", (id, result) =>
            {
                // Xử lý khi hoàn tất (nếu cần thiết, nhưng logic chính ở nút Hoàn tất)
            });
        }

        // --- 2. QUÉT VÀ BẮT ĐẦU ---
        [RelayCommand]
        private async Task ScanAndStart()
        {
            if (!int.TryParse(PostIdInput, out int postId))
            {
                StatusMessage = "ID trụ phải là số";
                return;
            }
            await StartChargingProcess(postId, null, null);
        }

        // Hàm chung xử lý Bắt đầu mới và Sạc tiếp
        private async Task StartChargingProcess(int postId, int? resId, int? vehId)
        {
            IsBusy = true;
            StatusMessage = "Đang khởi động...";
            try
            {
                // Nếu chưa có thông tin (lần đầu), gọi Validate
                if (resId == null && vehId == null)
                {
                    var validation = await _apiService.ValidateScanAsync(postId);
                    resId = validation.ReservationId;
                    vehId = validation.VehicleId;
                }

                // Lưu lại để dùng cho Resume
                _lastPostId = postId;
                _lastReservationId = resId;
                _lastVehicleId = vehId;

                // Gọi API Start
                var startDto = new CreateChargingSessionDto
                {
                    PostId = postId,
                    ReservationId = resId,
                    VehicleId = vehId,
                    VehiclePlate = "" // Quan trọng: Tránh lỗi 400 Bad Request
                };

                var session = await _apiService.StartSessionAsync(startDto);
                _currentSessionId = session.Id;

                // Kết nối SignalR và tham gia nhóm
                await EnsureSignalRConnected();
                await _hubConnection.InvokeAsync("JoinSessionGroup", _currentSessionId);

                // Cập nhật UI
                IsScanning = false;
                IsPaused = false;
                IsCharging = true;
                StatusMessage = "Đang sạc...";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Lỗi: {ex.Message}";
                MessageBox.Show(ex.Message);
            }
            finally { IsBusy = false; }
        }

        private async Task EnsureSignalRConnected()
        {
            if (_hubConnection.State == HubConnectionState.Disconnected)
            {
                try { await _hubConnection.StartAsync(); }
                catch { /* Log lỗi nếu cần */ }
            }
        }

        // --- 3. DỪNG SẠC (STOP) ---
        [RelayCommand]
        private async Task StopCharging()
        {
            try
            {
                StatusMessage = "Đang gửi lệnh dừng...";
                await _apiService.StopSessionAsync(_currentSessionId);
                // UI sẽ được cập nhật trong sự kiện "ReceiveSessionStopped" ở trên
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi dừng sạc: {ex.Message}");
            }
        }

        // --- 4. SẠC TIẾP (RESUME) ---
        [RelayCommand]
        private async Task ResumeCharging()
        {
            // Sử dụng lại thông tin cũ để tạo session mới nối tiếp
            await StartChargingProcess(_lastPostId, _lastReservationId, _lastVehicleId);
        }

        // --- 5. HOÀN TẤT (COMPLETE) ---
        [RelayCommand]
        private async Task CompleteCharging()
        {
            IsBusy = true;
            try
            {
                // 1. Gọi API báo Server là xong rồi, tính tiền đi
                var receipt = await _apiService.CompleteSessionAsync(_currentSessionId);

                // --- BỔ SUNG: DỌN DẸP SIGNALR ---
                if (_hubConnection != null)
                {
                    // Nếu đang kết nối thì xin rời nhóm trước (lịch sự)
                    if (_hubConnection.State == HubConnectionState.Connected)
                    {
                        try
                        {
                            // Rời nhóm chat của session này
                            await _hubConnection.InvokeAsync("LeaveSessionGroup", _currentSessionId);
                        }
                        catch { /* Kệ lỗi nếu server đã đóng trước */ }

                        // Ngắt kết nối socket luôn
                        await _hubConnection.StopAsync();
                    }

                    // Hủy đối tượng để giải phóng RAM
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null; // Xóa tham chiếu
                }
                // --------------------------------

                // 2. Mở màn hình Lịch sử (Biên lai)
                var historyWindow = _serviceProvider.GetRequiredService<ReceiptHistoryView>();

                // (Optional) Nếu bạn muốn truyền cái biên lai mới nhất sang để nó highlight lên
                if (historyWindow.DataContext is ReceiptHistoryViewModel vm)
                {
                    // Bạn có thể viết thêm hàm Reload hoặc AddManual bên ViewModel kia
                    // vm.Receipts.Insert(0, receipt); 
                }

                historyWindow.Show();

                // 3. Đóng cửa sổ sạc hiện tại
                // Cách đóng an toàn: Tìm cửa sổ nào đang giữ ViewModel này thì đóng nó
                foreach (Window window in Application.Current.Windows)
                {
                    if (window.DataContext == this)
                    {
                        window.Close();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hoàn tất: {ex.Message}");
            }
            finally { IsBusy = false; }
        }

        // 3. XỬ LÝ SIGNALR
        private async Task ConnectSignalR(int sessionId)
        {
            string hubUrl = "https://localhost:5001/hubs/charging"; // Đảm bảo Port đúng với Backend của bạn

            _hubConnection = new HubConnectionBuilder()
                .WithUrl(hubUrl, opts =>
                {
                    // BỎ QUA LỖI SSL (Chỉ dùng cho môi trường DEV)
                    opts.HttpMessageHandlerFactory = (message) =>
                    {
                        if (message is System.Net.Http.HttpClientHandler clientHandler)
                            // Luôn tin tưởng chứng chỉ -> Sửa lỗi kết nối localhost
                            clientHandler.ServerCertificateCustomValidationCallback +=
                                (sender, certificate, chain, sslPolicyErrors) => { return true; };
                        return message;
                    };
                })
                .WithAutomaticReconnect()
                .Build();

            // A. Lắng nghe cập nhật pin/tiền (ReceiveEnergyUpdate)
            _hubConnection.On<SessionUpdateDto>("ReceiveEnergyUpdate", (data) =>
            {
                // Cập nhật UI phải chạy trên Dispatcher
                Application.Current.Dispatcher.Invoke(() =>
                {
                    BatteryPercentage = data.BatteryPercentage;
                    EnergyConsumed = data.EnergyConsumed;
                    Cost = data.Cost;

                    // Chuyển đổi giây sang phút:giây
                    var t = TimeSpan.FromSeconds(data.TimeRemainTotalSeconds);
                    TimeRemaining = t.TotalHours >= 1
                        ? $"{t.Hours}h {t.Minutes}m"
                        : $"{t.Minutes}m {t.Seconds}s";
                });
            });

            // B. Lắng nghe khi sạc đầy hoặc dừng (ReceiveSessionStopped)
            // Lưu ý: Backend gửi (int sessionId, int status)
            _hubConnection.On<int, object>("ReceiveSessionStopped", (id, status) =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    StatusMessage = "Phiên sạc đã kết thúc.";
                    IsCharging = false;
                    MessageBox.Show($"Đã dừng sạc!\nTổng chi phí: {Cost:N0} VNĐ", "Hoàn tất");

                    // Tùy chọn: Đóng cửa sổ sạc hoặc quay lại màn hình scan
                    // IsScanning = true; 
                });
            });

            try
            {
                await _hubConnection.StartAsync();
                // Tham gia nhóm chat riêng của session này
                await _hubConnection.InvokeAsync("JoinSessionGroup", sessionId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối SignalR: {ex.Message}");
            }
        }
    }
}