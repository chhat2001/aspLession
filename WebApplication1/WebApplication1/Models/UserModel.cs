using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    [Table("AspNetUser")]
    public class UserModel
    {
        public int id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public int status { get; set; }
    }
}
