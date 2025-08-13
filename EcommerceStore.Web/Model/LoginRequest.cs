using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Web.Model
{
    public class LoginRequest
    {
        [Required]
        public string UserName {  get; set; }
        [Required]
        public string Password { get; set; }
        public string Role {  get; set; }

        
    }
}
