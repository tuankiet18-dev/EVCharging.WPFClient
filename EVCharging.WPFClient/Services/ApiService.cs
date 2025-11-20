using EVCharging.WPFClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EVCharging.WPFClient.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        // THAY BẰNG URL API CỦA BẠN (ví dụ: https://localhost:5001)
        private const string BaseUrl = "https://localhost:5001";

        public ApiService()
        {
            // 1. Tạo bộ xử lý để BỎ QUA lỗi SSL (Dành cho dev localhost)
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback =
                (sender, cert, chain, sslPolicyErrors) => true; // <--- Luôn return true (Tin tưởng tuyệt đối)

            // 2. Truyền handler vào HttpClient
            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(BaseUrl)
            };

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // === HÀM ĐĂNG NHẬP MỚI ===
        public async Task<NewUserDto> LoginAsync(LoginDto loginDto)
        {
            // Gọi đúng endpoint "api/account/login"
            var response = await _httpClient.PostAsJsonAsync("/api/account/login", loginDto);

            if (!response.IsSuccessStatusCode)
            {
                // Đọc tin nhắn lỗi (ví dụ: "Tên đăng nhập không hợp lệ")
                var errorContent = await response.Content.ReadAsStringAsync();
                // Ném lỗi để ViewModel bắt được
                throw new Exception(errorContent);
            }

            // Đọc DTO trả về
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return await response.Content.ReadFromJsonAsync<NewUserDto>(options);
        }

        // Hàm này được gọi sau khi login thành công để lưu Token
        public void SetAuthToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // (Các hàm gọi API khác sẽ ở đây...)
        public async Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto dto)
        {
            // Gọi API POST /api/reservation
            var response = await _httpClient.PostAsJsonAsync("/api/reservation", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Đặt chỗ thất bại: {error}");
            }

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<ReservationResponseDto>>();
            return result.Data; // Giả sử API trả về bọc trong object { message: "...", data: {...} }
        }

        // Gọi API: GET /api/vehicle/my (Hãy kiểm tra lại Route controller của bạn xem là vehicle hay vehicles)
        public async Task<List<VehicleResponseDto>> GetMyVehiclesAsync()
        {
            var response = await _httpClient.GetAsync("/api/vehicle/my-approved");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // <--- QUAN TRỌNG: Bỏ qua phân biệt hoa thường
            };

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<VehicleResponseDto>>(options);
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Lỗi lấy danh sách xe ({response.StatusCode}): {error}");
        }

        // Gọi API: GET /api/reservation/upcoming
        public async Task<List<ReservationResponseDto>> GetUpcomingReservationsAsync()
        {
            var response = await _httpClient.GetAsync("/api/reservation/history");

            if (response.IsSuccessStatusCode)
            {
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                return await response.Content.ReadFromJsonAsync<List<ReservationResponseDto>>(options);
            }

            return new List<ReservationResponseDto>(); // Trả về rỗng nếu lỗi
        }

        // Validate Scan (POST /api/charging/validate-scan?postId=...)
        public async Task<ValidateScanResponseDto> ValidateScanAsync(int postId)
        {
            // API trả về 409 Conflict nếu lỗi, nên cần try-catch hoặc check status code kỹ
            var response = await _httpClient.PostAsync($"/api/charging/validate-scan?postId={postId}", null);

            if (!response.IsSuccessStatusCode)
            {
                // Đọc lỗi JSON trả về (ví dụ: { "message": "Trụ đang bận" })
                // Nếu bạn chưa xử lý error model chuẩn thì đọc string tạm
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return await response.Content.ReadFromJsonAsync<ValidateScanResponseDto>(options);
        }

        // Start Session (POST /api/charging-sessions/start)
        public async Task<ChargingSessionDto> StartSessionAsync(CreateChargingSessionDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/charging-sessions/start", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Không thể bắt đầu sạc: {error}");
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return await response.Content.ReadFromJsonAsync<ChargingSessionDto>(options);
        }

        // Stop Session (POST /api/charging-sessions/{id}/stop)
        public async Task StopSessionAsync(int sessionId)
        {
            var response = await _httpClient.PostAsync($"/api/charging-sessions/{sessionId}/stop", null);
            if (!response.IsSuccessStatusCode) throw new Exception("Lỗi dừng sạc");
        }

        // POST /api/charging-sessions/{id}/complete
        public async Task<ReceiptDto> CompleteSessionAsync(int sessionId)
        {
            var response = await _httpClient.PostAsync($"/api/charging-sessions/{sessionId}/complete", null);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Lỗi hoàn tất: {error}");
            }

            var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return await response.Content.ReadFromJsonAsync<ReceiptDto>(options);
        }

        public async Task<List<ReceiptDto>> GetReceiptHistoryAsync()
        {
            // Giả sử API của bạn là: GET /api/receipts
            // (Bạn nhớ kiểm tra lại route bên Backend nhé)
            var response = await _httpClient.GetAsync("/api/receipts?pageNumber=1&pageSize=5"); // Lấy 100 cái xem cho đã
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"API Error: {response.StatusCode}");
            }

            // --- ĐOẠN DEBUG ---
            var json = await response.Content.ReadAsStringAsync();
            System.Windows.MessageBox.Show(json, "JSON Raw Data");
            // ------------------

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<PagedResult<ReceiptDto>>(json, options);

            return result?.Items ?? new List<ReceiptDto>();
        }

        public async Task<ReceiptDetailDto> GetReceiptDetailAsync(int id)
        {
            var response = await _httpClient.GetAsync($"/api/receipts/{id}");

            if (response.IsSuccessStatusCode)
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return await response.Content.ReadFromJsonAsync<ReceiptDetailDto>(options);
            }

            return null;
        }
    }

    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
    }
}
