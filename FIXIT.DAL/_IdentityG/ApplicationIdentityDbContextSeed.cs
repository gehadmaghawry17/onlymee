using FIXIT.DAL.Models.IdentityG;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIXIT.DAL._IdentityG
{
    public static class ApplicationIdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<ApplicationUser> userManger)
        {
            if(!userManger.Users.Any())
            {
                var user = new ApplicationUser()
                {
                    DisplayName = "Gehad Maghawry",
                    Email = "gehadmaghawry17@gmail.com",
                    UserName = "gehadmaghawry17",
                    PhoneNumber = "01017240212"
                };
                await userManger.CreateAsync(user,"P@ss0rd");
            }
        }


    }
}
