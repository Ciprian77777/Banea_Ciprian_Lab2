using System.ComponentModel.DataAnnotations;

namespace Banea_Ciprian_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }
        public string FirstName { get; set; } // Add this property
        public string LastName { get; set; }  // Add this property
        public string Adress { get; set; }    // Add this property (spelling as in your code)
        public string Email { get; set; }     // Add this property
        public string Phone { get; set; }     // Add this property
        [Display(Name = "Full Name")]
        public string? FullName
        {
            get
            {
                return FirstName + " " + LastName;
            }
        }
        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}
