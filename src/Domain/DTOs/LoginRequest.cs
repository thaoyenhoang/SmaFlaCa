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
        public string? emailOrUsername { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? password { get; set; }
        public LoginRequest() { }
    }
}
