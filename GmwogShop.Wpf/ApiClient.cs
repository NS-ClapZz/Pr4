using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using GmwogShop.Shared.Models;
using Newtonsoft.Json;

namespace GmwogShop.Wpf
{
    public class ApiClient
    {
        private static readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5214/")
        };

        public static ApiClient Instance { get; } = new ApiClient();

        public string Token { get; private set; }
        public int AccountId { get; private set; }
        public string LoginName { get; private set; }
        public string Role { get; private set; }

        public bool IsAuthorized
        {
            get { return !string.IsNullOrEmpty(Token); }
        }

        public bool IsAdmin
        {
            get { return IsAuthorized && Role == "Admin"; }
        }

        private void ApplyToken()
        {
            if (IsAuthorized)
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
            else
                _http.DefaultRequestHeaders.Authorization = null;
        }

        public void Logout()
        {
            Token = null;
            AccountId = 0;
            LoginName = null;
            Role = null;
            ApplyToken();
        }

        private async Task<T> GetAsync<T>(string url)
        {
            var resp = await _http.GetAsync(url);
            var text = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new Exception(CleanError(text, resp.ReasonPhrase));
            return JsonConvert.DeserializeObject<T>(text);
        }

        private async Task<T> SendJsonAsync<T>(HttpMethod method, string url, object body)
        {
            var req = new HttpRequestMessage(method, url);
            if (body != null)
            {
                string json = JsonConvert.SerializeObject(body);
                req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }
            var resp = await _http.SendAsync(req);
            var text = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new Exception(CleanError(text, resp.ReasonPhrase));
            if (typeof(T) == typeof(bool))
                return (T)(object)true;
            if (string.IsNullOrWhiteSpace(text))
                return default(T);
            return JsonConvert.DeserializeObject<T>(text);
        }

        private static string CleanError(string text, string fallback)
        {
            if (string.IsNullOrWhiteSpace(text))
                return fallback;
            string trimmed = text.Trim().Trim('"');
            if (trimmed.Length > 250)
                return fallback;
            return trimmed;
        }

        public async Task<AuthResponse> LoginAsync(string login, string password)
        {
            var res = await SendJsonAsync<AuthResponse>(HttpMethod.Post, "api/auth/login", new LoginRequest
            {
                Login = login,
                Password = password
            });
            Token = res.Token;
            AccountId = res.AccountId;
            LoginName = res.Login;
            Role = res.Role;
            ApplyToken();
            return res;
        }

        public async Task<AuthResponse> RegisterAsync(string login, string password, string confirm)
        {
            var res = await SendJsonAsync<AuthResponse>(HttpMethod.Post, "api/auth/register", new RegisterRequest
            {
                Login = login,
                Password = password,
                ConfirmPassword = confirm
            });
            Token = res.Token;
            AccountId = res.AccountId;
            LoginName = res.Login;
            Role = res.Role;
            ApplyToken();
            return res;
        }

        public Task<List<CategoryDto>> GetCategoriesAsync()
        {
            return GetAsync<List<CategoryDto>>("api/categories");
        }

        public Task<List<GoodDto>> GetGoodsAsync(string search, int? categoryId, decimal? minPrice, decimal? maxPrice, bool includeInactive = false)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(search))
                parts.Add("search=" + Uri.EscapeDataString(search.Trim()));
            if (categoryId.HasValue && categoryId.Value > 0)
                parts.Add("categoryId=" + categoryId.Value);
            if (minPrice.HasValue)
                parts.Add("minPrice=" + minPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (maxPrice.HasValue)
                parts.Add("maxPrice=" + maxPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
            if (includeInactive)
                parts.Add("includeInactive=true");

            string url = "api/goods";
            if (parts.Count > 0)
                url += "?" + string.Join("&", parts);
            return GetAsync<List<GoodDto>>(url);
        }

        public Task<GoodDetailsDto> GetGoodDetailsAsync(int goodId)
        {
            return GetAsync<GoodDetailsDto>("api/goods/" + goodId);
        }

        public Task<List<CartItemDto>> GetCartAsync()
        {
            return GetAsync<List<CartItemDto>>("api/cart");
        }

        public Task AddToCartAsync(int goodId, int qty)
        {
            return SendJsonAsync<bool>(HttpMethod.Post, "api/cart", new AddCartRequest { GoodId = goodId, Qty = qty });
        }

        public Task UpdateCartQtyAsync(int basketItemId, int qty)
        {
            return SendJsonAsync<bool>(HttpMethod.Put, "api/cart/" + basketItemId, new UpdateCartQtyRequest { Qty = qty });
        }

        public Task RemoveFromCartAsync(int basketItemId)
        {
            return SendJsonAsync<bool>(HttpMethod.Delete, "api/cart/" + basketItemId, null);
        }

        public Task<List<WishItemDto>> GetWishListAsync()
        {
            return GetAsync<List<WishItemDto>>("api/wish");
        }

        public Task AddWishAsync(int goodId)
        {
            return SendJsonAsync<bool>(HttpMethod.Post, "api/wish/" + goodId, null);
        }

        public Task RemoveWishAsync(int goodId)
        {
            return SendJsonAsync<bool>(HttpMethod.Delete, "api/wish/" + goodId, null);
        }

        public Task<List<PvzDto>> GetPvzAsync(bool includeInactive = false)
        {
            return GetAsync<List<PvzDto>>("api/pvz" + (includeInactive ? "?includeInactive=true" : ""));
        }

        public Task<OrderDto> CreateOrderAsync(CreateOrderRequest req)
        {
            return SendJsonAsync<OrderDto>(HttpMethod.Post, "api/orders", req);
        }

        public Task<List<OrderDto>> GetMyOrdersAsync(string sort)
        {
            return GetAsync<List<OrderDto>>("api/orders/my?sort=" + sort);
        }

        public Task<List<OrderDto>> GetAllOrdersAsync()
        {
            return GetAsync<List<OrderDto>>("api/orders/all");
        }

        public Task<List<OrderStateDto>> GetOrderStatesAsync()
        {
            return GetAsync<List<OrderStateDto>>("api/orders/states");
        }

        public Task UpdateOrderStateAsync(int orderId, int stateId)
        {
            return SendJsonAsync<bool>(new HttpMethod("PATCH"), "api/orders/" + orderId + "/state", new UpdateOrderStateRequest { StateId = stateId });
        }

        public Task<ReviewDto> AddReviewAsync(int goodId, int score, string text)
        {
            return SendJsonAsync<ReviewDto>(HttpMethod.Post, "api/reviews", new CreateReviewRequest
            {
                GoodId = goodId,
                Score = score,
                ReviewText = text
            });
        }

        public Task<List<ReviewDto>> GetAllReviewsAsync()
        {
            return GetAsync<List<ReviewDto>>("api/reviews/all");
        }

        public Task DeleteReviewAsync(int reviewId)
        {
            return SendJsonAsync<bool>(HttpMethod.Delete, "api/reviews/" + reviewId, null);
        }

        public Task<GoodDto> CreateGoodAsync(SaveGoodRequest req)
        {
            return SendJsonAsync<GoodDto>(HttpMethod.Post, "api/goods", req);
        }

        public Task<GoodDto> UpdateGoodAsync(int id, SaveGoodRequest req)
        {
            return SendJsonAsync<GoodDto>(HttpMethod.Put, "api/goods/" + id, req);
        }

        public Task UpdateGoodActiveAsync(int id, bool isActive)
        {
            return SendJsonAsync<bool>(new HttpMethod("PATCH"), "api/goods/" + id + "/active", new ActiveUpdateRequest { IsActive = isActive });
        }

        public Task<CategoryDto> CreateCategoryAsync(string title)
        {
            return SendJsonAsync<CategoryDto>(HttpMethod.Post, "api/categories", new SaveCategoryRequest { Title = title });
        }

        public Task<CategoryDto> UpdateCategoryAsync(int id, string title)
        {
            return SendJsonAsync<CategoryDto>(HttpMethod.Put, "api/categories/" + id, new SaveCategoryRequest { Title = title });
        }

        public Task<PvzDto> CreatePvzAsync(SavePvzRequest req)
        {
            return SendJsonAsync<PvzDto>(HttpMethod.Post, "api/pvz", req);
        }

        public Task<PvzDto> UpdatePvzAsync(int id, SavePvzRequest req)
        {
            return SendJsonAsync<PvzDto>(HttpMethod.Put, "api/pvz/" + id, req);
        }
    }
}
