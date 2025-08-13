using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Web.Pages.Admin
{
    public class AddProductModel : PageModel
    {
        private readonly ECommerceDbContext _db;

        private readonly IWebHostEnvironment _env;

        public AddProductModel(ECommerceDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty]
        public Product Product {  get; set; }

        [Required]
        [BindProperty]
        public IFormFile ImageFile { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Product.ImageUrl");
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if(ImageFile != null)
            {
                var UploadFolder = Path.Combine(_env.WebRootPath, "images");
                var UniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(UploadFolder, UniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(fileStream);
                }
                Product.ImageUrl = "/images/" + UniqueFileName;
                
            }
            _db.Products.Add(Product);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Product added successfully!";
            return RedirectToPage("/Admin/Product");
        }
    }
}
