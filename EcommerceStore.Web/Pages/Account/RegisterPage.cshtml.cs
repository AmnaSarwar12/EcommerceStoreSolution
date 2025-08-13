using EcommerceStore.Api.Model;
using EcommerceStore.Data.Data;
using EcommerceStore.Web.Model;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Text;

namespace EcommerceStore.Web.Pages.Account
{
    public class RegisterPageModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public RegisterPageModel(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            
        }

        [BindProperty]
        public RegisterRequest RegisterRequest { get; set; }
        public string ErrorMessage { get; set; }
        public async Task<IActionResult> OnPostAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = _config["ApiBaseUrl"] + "/api/Auth/register";
            var json = JsonSerializer.Serialize(RegisterRequest);
            System.Diagnostics.Debug.WriteLine(json);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(apiUrl, content);
            if(response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Account/LoginPage");
            }
            ErrorMessage = await response.Content.ReadAsStringAsync();
            return Page();
        }
        public void OnGet()
        {
        }
    }
}
