using EcommerceStore.Core.Model;
using EcommerceStore.Data.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceStore.Web.Pages.Admin
{
    public class EditProductModel : PageModel
    {
        private readonly ECommerceDbContext _db;
        private readonly IWebHostEnvironment _env;

        public EditProductModel(ECommerceDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [BindProperty]
        public Product Product { get; set; }
        [BindProperty]
        public IFormFile ImageFile {  get; set; }
        public async Task<IActionResult> OnGetAsync(int id) 
        {
            Product = await _db.Products.FindAsync(id);
            if(Product == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("Product.ImageUrl");
            if (!ModelState.IsValid)
            {
                return Page();
            }
            var existingProduct = await _db.Products.FindAsync(Product.Id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            //update feilds
            existingProduct.Name = Product.Name;
            existingProduct.Description = Product.Description;
            existingProduct.Price = Product.Price;

            if(ImageFile != null)
            {
                var uploadFiles = Path.Combine(_env.WebRootPath, "images");
                var UniqueFile = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                var filePath = Path.Combine(uploadFiles, UniqueFile);

                using(var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }
                existingProduct.ImageUrl = "/images/" + UniqueFile;
            }
            await _db.SaveChangesAsync();
            TempData["Message"] = "Product updated successfully!";
            return RedirectToPage("/Admin/Product");

        }
    }
}
