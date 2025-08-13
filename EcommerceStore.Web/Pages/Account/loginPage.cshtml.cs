using EcommerceStore.Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace EcommerceStore.Web.Pages.Account
{
    public class loginPageModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public loginPageModel(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [BindProperty]
        public LoginRequest LoginRequest { get; set; }
        public string ErrorMessage {  get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _config["ApiBaseUrl"] + "/api/Auth/login";
            var json = JsonSerializer.Serialize(LoginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(apiUrl, content);

            if(!response.IsSuccessStatusCode)
            {
                ErrorMessage = await response.Content.ReadAsStringAsync();
                return Page();
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true}
                );
            HttpContext.Response.Cookies.Append("jwt", result.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict
            });
            HttpContext.Session.SetString("JWTToken", result.Token);
            HttpContext.Session.SetString("UserId", result.UserId.ToString());
            HttpContext.Session.SetString("Role", result.Role);
            if(result.Role == "Admin") {
                return RedirectToPage("/Admin/Product");
            }

            return RedirectToPage("/Products/Index");
        }

        public void OnGet()
        {
        }

        public class AuthResponse
        {
            public string Token { get; set; }
            public string Username { get; set; }
            public int UserId { get; set; }
            public string Role {  get; set; }
        }
    }
}
