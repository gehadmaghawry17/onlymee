using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIXIT.BLL.DTOs.IdentityDTOs
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email {  get; set; }
        [Required]
        //[DataType(DataType.Password)] //hashing only used when i have view
        public string Password { get; set; }
    }
}
