using System.ComponentModel.DataAnnotations;
namespace Project.Core.Models.Security
{
    public class Login
    {
        
        [Required(ErrorMessage = "Please enter username")]
        [RegularExpression(@"^\S*$", ErrorMessage = "No white space allowed.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Please enter password")]
        public string Password { get; set; }
    }
}
