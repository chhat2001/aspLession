using System.ComponentModel.DataAnnotations;

namespace MyWeb.Models
{
    public class Users
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "សូមបញ្ចូលឈ្មោះអ្នកប្រើប្រាស់")]
        [StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "សូមបញ្ចូលអ៊ីមែល")]
        [EmailAddress(ErrorMessage = "ទម្រង់អ៊ីមែលមិនត្រឹមត្រូវ")]
        public string Email { get; set; }

        [Required(ErrorMessage = "សូមបញ្ចូលលេខសម្ងាត់")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "លេខសម្ងាត់ត្រូវមានយ៉ាងតិច ៦ ខ្ទង់")]
        public string Password { get; set; }
    }
}