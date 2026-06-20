using System.ComponentModel.DataAnnotations;

namespace WebRegister.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public DateTime Create_date { get; set; }
        [Required]
        public string Status { get; set; }
    }
}
