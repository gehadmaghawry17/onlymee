using FIXIT.DAL.Models.IdentityG;

namespace FIXIT.DAL.Models.IdentityG
{
    // address property user 
    // payment we add new one 
    public class Address :BaseClass
    {
        public string Name { get; set; }=null;
        public string FirstName { get; set; }=null ;
        public string LastName { get; set; } = null;

        public string Street { get; set; } = null;
        public string City { get; set; } = null;
        public string ApplicationId { get; set; }//FK 
        public ApplicationUser User {  get; set; } = null; //nav property

    }
}