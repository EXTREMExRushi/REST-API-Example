using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace REST_API_Example.Model
{
    public class User
    {
        public int Id { get; set; }

        // Required + Length validation
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters")]
        public string Name { get; set; }

        // Email validation
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        // Phone validation
        [Phone(ErrorMessage = "Invalid phone number")]
        public string Phone { get; set; }

        // Age range validation
        [Range(18, 60, ErrorMessage = "Age must be between 18 and 60")]
        public int Age { get; set; }

        // Password validation
        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        // Confirm password
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [NotMapped]
        public string ConfirmPassword { get; set; }

        // Custom regex (only alphabets allowed)
        [RegularExpression(@"^[A-Za-z]+$", ErrorMessage = "Country must contain only letters")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Role is required.Admin or User ")]
        [StringLength(5, MinimumLength = 5, ErrorMessage = "Role must be at 5 characters")]
        public string Role { get; set; } = "User"; // Admin / User
    }
}
