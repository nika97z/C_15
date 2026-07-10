namespace C_15.Models
{
    internal class Book
    {
        public Book(string author, string title)
        {
            Author = author;
            Title = title;
        }

        public string Author { get; set; }

        public string Title { get; set; }

        public override string? ToString()
        {
            return $"{Title} by {Author}";
        }
    }

}
