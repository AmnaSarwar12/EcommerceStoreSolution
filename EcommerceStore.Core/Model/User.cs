using System.ComponentModel.DataAnnotations;

namespace EcommerceStore.Api.Model
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string UserName {  get; set; }

        [Required]
        public byte[] PasswordHash {  get; set; }

        [Required]
        public byte[] passwordSalt { get; set; }

        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
