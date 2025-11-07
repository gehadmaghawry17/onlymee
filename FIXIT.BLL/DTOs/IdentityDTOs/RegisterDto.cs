using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIXIT.BLL.DTOs.IdentityDTOs
{
    public class RegisterDto
    {
        [Required]
        public string DisplayName { get; set;} = null;
        [Required]
        [EmailAddress]
        public string Email { get; set;} = null;
        //make validation here in stead of program.cs 
        // to not excute end point from the first i prevent user from creating password مش مطابق لل عاوزة
        [Required]
        [RegularExpression(@"^(?=(?:.*[A-Za-z]){5,})(?=(?:.*\d){2,})(?=.*#).{8,}$",
         ErrorMessage = "Password must contain at least 5 letters, 2 numbers, and the '#' symbol.")]
        public string Password { get; set; } = null;
        [Required]
        public string Phone {get; set;} = null;
    }
}
