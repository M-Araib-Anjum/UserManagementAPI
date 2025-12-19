using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "must write name")]
        public string Name { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Email format is no valid")]
        public string Email { get; set; } = string.Empty;
    }
}