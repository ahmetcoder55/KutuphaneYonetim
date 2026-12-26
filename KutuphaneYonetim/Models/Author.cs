namespace KutuphaneYonetim.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = String.Empty;

        public string LastName { get; set; } = String.Empty;

        public string?  Biography { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
