using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EcommerceStore.Web.Model
{
    public class RegisterRequest
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
        public string Role { get; set; } = "User";
    }
}
