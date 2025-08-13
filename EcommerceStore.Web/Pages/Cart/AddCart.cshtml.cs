using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using EcommerceStore.Web.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Security.Claims;

namespace EcommerceStore.Web.Pages.Cart
{
    public class AddCartModel : PageModel
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration _config;

        public AddCartModel(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            this.httpClientFactory = httpClientFactory;
            _config = config;
            
        }

        [BindProperty]
        public int ProductId {  get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = HttpContext.Session.GetString("JWTToken");
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                return RedirectToPage("/Account/LoginPage");
            }
                var client = httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
           
                var cartRequest = new CartRequest
                {
                    ProductId = ProductId,
                    Quantity = 1,
                    UserId = int.Parse(userId)
                };

            var response = await client.PostAsJsonAsync(
                _config["ApiBaseUrl"] + "/api/Cart/add", cartRequest);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Cart/CartIndex");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, error);
            return Page();

            
        }
        public void OnGet()
        {
        }
    }
}
