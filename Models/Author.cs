using System.ComponentModel.DataAnnotations.Schema;

namespace Nyitrai_Kamilla_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [NotMapped]
        public string AuthorName => $"{FirstName} {LastName}".Trim();
    }
}
