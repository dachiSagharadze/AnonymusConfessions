using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos
{
    public class RegisterDto
    {
        [Required]
        [MinLength(7, ErrorMessage = "Username must be at least 8 characters")]
        public string Username { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [MinLength(7, ErrorMessage = "Password must be at least 8 characters")]
        public string Password { get; set; } = null!;
    }
}