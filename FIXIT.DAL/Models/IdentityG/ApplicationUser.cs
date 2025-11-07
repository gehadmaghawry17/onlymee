using FIXIT.DAL.Models.IdentityG;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FIXIT.DAL.Models.IdentityG
{
    public class ApplicationUser :IdentityUser
    {
        //another db
        public string DisplayName { get; set; } = null;
        public Address Address {  get; set; } = null; //nav property 
    }
}
