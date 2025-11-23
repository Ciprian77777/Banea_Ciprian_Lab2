using System.ComponentModel.DataAnnotations;

namespace Banea_Ciprian_Lab2.Models
{
    public class Member
    {
        public int ID { get; set; }

        [RegularExpression(@"^[A-Z][a-zA-Z\s-]*$",
            ErrorMessage = "Prenumele trebuie să înceapă cu majusculă și să conțină doar litere, spații sau '-'.")]
        [StringLength(30, MinimumLength = 3)]
        public string FirstName { get; set; }

        [RegularExpression(@"^[A-Z][a-zA-Z\s-]*$",
            ErrorMessage = "Numele trebuie să înceapă cu majusculă și să conțină doar litere, spații sau '-'.")]
        [StringLength(30, MinimumLength = 3)]
        public string LastName { get; set; }

        [StringLength(70)]
        public string Adress { get; set; }

        [EmailAddress(ErrorMessage = "Adresa de email nu este validă.")]
        public string Email { get; set; }

        [RegularExpression(@"^0\d{3}[-. ]?\d{3}[-. ]?\d{3}$",
            ErrorMessage = "Telefonul trebuie sa fie de forma 0722-123-123 / 0722 123 123 și să înceapă cu 0.")]
        public string Phone { get; set; }

        [Display(Name = "Full Name")]
        public string? FullName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }

        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}
