using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Api.DTO
{
    public class RegisterDto
    {
        [Required]
        public string UserName {  get; set; }
        [Required]
        public string Password { get; set; }
        public string Role { get; set; } = "User";
    }
}
