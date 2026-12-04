using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmaFlaCa_Domain.DTOs
{
    public class LoginRequest
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string? email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6), MaxLength(100)]

        public string? password { get; set; }
        public LoginRequest() { }
    }
}
