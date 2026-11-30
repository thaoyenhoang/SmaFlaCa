using System.ComponentModel.DataAnnotations;
namespace SmaFlaCa_PL.DTOs
{
    public class LoginRequest
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string? email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? password { get; set; } 
    }
}
