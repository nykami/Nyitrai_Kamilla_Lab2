using System.ComponentModel.DataAnnotations;

namespace Nyitrai_Kamilla_Lab2.Models
{
    public class Publisher
    {
        public int ID { get; set; }

        public string PublisherName { get; set; }

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; } // navigation property
    }
}
